using BCrypt.Net;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using WebAPI.MODEL;
using WebAPI.MODEL.Configuration;
using WebAPI.MODEL.DTO;

namespace WebAPI.DATAS.Repository
{
    public class UserRepository
    {
        private readonly string SecretKey;
        private readonly RolesRepository _rolesRepository;

        public UserRepository(IOptions<JwtConfig> config, RolesRepository rolesRepository)
        {
            SecretKey = config.Value.Secret;
            _rolesRepository = rolesRepository;
        }

        public string GenerateToken(USERS user, List<string> roles)
        {
            var claims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id_Usuario.ToString()),
                    new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                };

            //Agregar cada rol asociado al usuario a los claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(SecretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(3),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }



        //METODO PARA OBTENER UN USUARIO EXISTENTE EN LA BD
        private USERS ObtenerUsuarioPorNombre(string name)
        {
            USERS ExistentUser = new USERS();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("ObtenerUsuarioPorNombre", connection);
                    cmd.Parameters.AddWithValue("Nombre_Usuario",name);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ExistentUser.Id_Usuario = Convert.ToInt32(dataReader["Id_Usuario"].ToString());
                        ExistentUser.Nombre_Usuario = dataReader["Nombre_Usuario"].ToString();
                        ExistentUser.PasswordHash = dataReader["PasswordHash"].ToString();
                    }

                    return ExistentUser;
                    connection.Close();


                }
                catch
                {
                    ExistentUser = null;
                    return ExistentUser;
                }
            }
        }

        public List<USERS> ObtenerUsuario()
        {
            List<USERS> ListUsers = new List<USERS>();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("ObtenerUsuario", connection);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataReader dataReader = cmd.ExecuteReader();

                    while (dataReader.Read())
                    {
                        ListUsers.Add(new USERS()
                        {
                            Id_Usuario = Convert.ToInt32(dataReader["Id_Usuario"].ToString()),
                            Nombre = dataReader["Nombre"].ToString(),
                            Apellido = dataReader["Apellido"].ToString(),
                            Nombre_Usuario = dataReader["Nombre_Usuario"].ToString(),
                            PasswordHash = dataReader["PasswordHash"].ToString(),
                            Estado = Convert.ToBoolean(dataReader["Estado"].ToString()),
                        });
                    }

                    return ListUsers;
                    connection.Close();
                }
                catch
                {
                    ListUsers = null;
                    return ListUsers;
                }
            }

        }
        


        //Metodo para Registrar un nuevo User
        public UserResponseDTO RegisterNewUser(UserRegisterDTO user)
        {
            bool result = true;
            UserResponseDTO RegisterResponses = new UserResponseDTO();

            using (SqlConnection connection = new SqlConnection(DBConnection.Connect()))
            {
                try
                {
                    connection.Open();

                    //Personalizar nuestro comando a la BD
                    SqlCommand cmd = new SqlCommand("InsertarNewUser", connection);
                    cmd.Parameters.AddWithValue("NombreUsuario", user.Nombre_Usuario);
                    cmd.Parameters.AddWithValue("PasswordHash", BCrypt.Net.BCrypt.HashPassword(user.PasswordHash));
                    cmd.Parameters.Add("Result", SqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.ExecuteNonQuery();

                    result = Convert.ToBoolean(cmd.Parameters["Result"].Value);


                    if (result==true)
                    {

                        //var token = GenerateToken(ObtenerUsuarioPorNombre(user.Nombre_Usuario));
                        var token = "";

                        return RegisterResponses = new UserResponseDTO
                        {
                            Result = true,
                            Token = token,
                            Errors = null
                        }; 

                    }
                    else 
                    {
                        return RegisterResponses = new UserResponseDTO
                        {
                            Result = false,
                            Token = "",
                            Errors = new List<string>
                            {
                                "El Registro no se completo en la BD"
                            }
                        };

                    }

                    connection.Close();


                }
                catch
                {
                    return RegisterResponses = new UserResponseDTO
                    {
                        Result = false,
                        Token = "",
                        Errors = new List<string>
                            {
                                "El proceso de Registro no fue Satisfactorio"
                            }
                    };
                }
            }
        }

        // Metodo para Autenticar un Usuario (Login)
        public UserResponseDTO AuthenticateUser(UserLoginDTO dataUser)
        {
            //CREANDO LA INSTANCIA PARA LA RESPUESTA
            UserResponseDTO LoginResponse = new UserResponseDTO();
            try
            {
                //CREANDO LA INSTANCIA PARA CAPTURAR EL RESULTADO DE LA BUSQUEDA DEL USER EN LA BD
                USERS existentUser = new USERS();
                existentUser = ObtenerUsuarioPorNombre(dataUser.Nombre_Usuario);


                if (existentUser == null && existentUser.Id_Usuario == 0)
                {
                    return LoginResponse = new UserResponseDTO
                    {
                        Result = false,
                        Token = "",
                        Errors = new List<string>
                    {
                        "User does not exist"
                    }
                    };
                }
                else
                {
                    bool IsValidPassword = BCrypt.Net.BCrypt.Verify(dataUser.PasswordHash, existentUser.PasswordHash);
                        
                    if (IsValidPassword == true)
                    {
                        var listRoles = _rolesRepository.GetUserRoles(Convert.ToString(existentUser.Id_Usuario));
                            
                        return LoginResponse = new UserResponseDTO
                        {
                            Result = true,
                            Token = GenerateToken(existentUser, listRoles),
                            Errors = null
                        };
                    }
                    else
                    {
                        return LoginResponse = new UserResponseDTO
                        {
                            Result = false,
                            Token = "",
                            Errors = new List<string>
                        {
                            "Password is not Valid"
                        }
                        };
                    }
                }
            }
            catch
            {
                return LoginResponse = new UserResponseDTO
                {
                    Result = false,
                    Token = "",
                    Errors = new List<string>
                        {
                            "There was a problem"
                        }
                };
            }
            
                    
        }
    }
}
