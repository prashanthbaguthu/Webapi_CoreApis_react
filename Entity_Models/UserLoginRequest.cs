using ProtoBuf;

namespace Webapi_CoreApis.Entity_Models
{
    public class UserLoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    [ProtoContract]
    public class UserLoginRequestProto
    {
        [ProtoMember(1)]
        public string? Username { get; set; }

        [ProtoMember(2)]
        public string? Password { get; set; }
    }
}
