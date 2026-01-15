using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using QCore.QM.DAL.Interface;
using QCore.QM.Database;
using QCore.QM.DTO.DataModel;
using QCore.QM.DTO.ServicePoint;

namespace QCore.QM.Mapper.Resolvers
{
    //Resolvers are used to allow dependency injected services to be used in mapping
    internal class OtpMaxTriesResolver : IValueResolver<OTP, OtpDto, int>
    {
        private readonly IOtpMgr _otpMgr;

        public OtpMaxTriesResolver(IOtpMgr otpMgr)
        {
            _otpMgr = otpMgr;
        }

        // Resolve logic: Fetch latest price using the injected service
        public int Resolve(OTP source, OtpDto destination, int destMember, ResolutionContext context)
        {
            return _otpMgr.GetOtpMaxTries(); // Use the service
        }
    }
}
