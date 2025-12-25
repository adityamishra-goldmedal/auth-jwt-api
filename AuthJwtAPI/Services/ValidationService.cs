using AuthJwtAPI.Models;
using AuthJwtAPI.Repositories;
using Dapper;

namespace AuthJwtAPI.Services
{
    public class ValidationService : IValidationService
    {
        private readonly IDapperRepository _repository;
        private readonly IJwtService _jwtService;

        public ValidationService(IDapperRepository repository, IJwtService jwtService)
        {
            _repository = repository;
            _jwtService = jwtService;
        }

        public async Task<ApiResponse<UserOtherDto>> ValidateOtherUserAsync(ValidationOtherAction request)
        {
            try
            {
                // 1️⃣ Validate credentials
                var validateParams = new DynamicParameters();
                validateParams.Add("@userid", request.usernm);
                validateParams.Add("@pwd", request.pwd);
                validateParams.Add("@projectname", request.application);   

                // --validuserother 'it@goldmedalindia.com' ,'Abc@12345'  ,''    
                var user = await _repository.QuerySingleAsync<dynamic>(
                    "validuserother",
                    validateParams
                );

                if (user == null)
                {
                    return new ApiResponse<UserOtherDto>
                    {
                        Result = false,
                        Message = "User Name Or Password Is Incorrect"
                    };
                }
                //int userId = Convert.ToInt32(data.UserId);
                int uid = Convert.ToInt32(user.SlNo);
                string lognm = user.usernm;
                string name = user.name;
                string stat = user.stat;

                // 2️⃣ Insert login record
                var loginParams = new DynamicParameters();
                loginParams.Add("@userlogid", uid);
                loginParams.Add("@userlognm", lognm);
                loginParams.Add("@usernm", name);
                loginParams.Add("@deviceid", request.ip);
                loginParams.Add("@status", stat);
                loginParams.Add("@issuccess", true);

                //           @userlogid int,
                //   @userlognm varchar(300) ,
                //@usernm varchar(300) ,
                //@deviceid varchar(200),
                //@status varchar(50),
                //@issuccess bit
                int loginResult = await _repository.ExecuteAsync("dcrlogindetladd", loginParams);

                if (loginResult <= 0)
                {
                    return new ApiResponse<UserOtherDto>
                    {
                        Result = false,
                        Message = "Something went wrong while logging in"
                    };
                }

                // 3️⃣ Retrieve login details
                var detailParams = new DynamicParameters();
                detailParams.Add("@userid", request.usernm);

                var log = await _repository.QuerySingleAsync<dynamic>(
                    "dcrlogindetlshow",
                    detailParams
                );

                if (log == null)
                {
                    return new ApiResponse<UserOtherDto>
                    {
                        Result = false,
                        Message = "Failed to retrieve login details"
                    };
                }

                // 4️⃣ Generate JWT Token
                var token = _jwtService.GenerateToken(
                    log.usernm,
                    log.userlogid,
                    log.usercat
                );

                // 5️⃣ Prepare DTO
                var dto = new UserOtherDto
                {
                    UserLogId = Convert.ToInt32(log.userlogid),
                    UserLogNm = log.userlognm,
                    Usernm = log.usernm,
                    StateId = Convert.ToInt32(log.stateid),
                    Status = log.status,
                    IsSuccess = log.issuccess,
                    IsBlock = log.isblock,
                    UniqueKey = token,      // JWT token returned
                    UserCat = log.usercat
                };

                return new ApiResponse<UserOtherDto>
                {
                    Result = true,
                    Message = "",
                    Data = dto
                };
            }
            catch (Exception)
            {

                throw;
            }
            

        }
    }
}
