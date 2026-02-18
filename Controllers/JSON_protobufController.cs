using Microsoft.AspNetCore.Mvc;
using ProtoBuf;
using System.Diagnostics;
using System.Text.Json;
using Webapi_CoreApis.Entity_Models;

namespace Webapi_CoreApis.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SerializationTestController : ControllerBase
    {
        [HttpPost("json")]
        public IActionResult JsonTest(UserLoginRequest request)
        {
            // Stopwatch for timing
            var watch = Stopwatch.StartNew();

            // Serialize JSON
            string jsonData = JsonSerializer.Serialize(request);
            byte[] jsonBytes = System.Text.Encoding.UTF8.GetBytes(jsonData);

            // Deserialize JSON
            var deserialized = JsonSerializer.Deserialize<UserLoginRequest>(jsonData);

            watch.Stop();
            return Ok(new
            {
                Type = "JSON",
                SizeInBytes = jsonBytes.Length,
                TimeInMilliseconds = watch.ElapsedMilliseconds
            });
        }

        [HttpPost("protobuf")]
        public IActionResult ProtobufTest(UserLoginRequestProto request)
        {
            var watch = Stopwatch.StartNew();
            byte[] protoBytes;

            // Serialize Protobuf
            using (var ms = new MemoryStream())
            {
                Serializer.Serialize(ms, request);
                protoBytes = ms.ToArray();
            }

            // Deserialize Protobuf
            using (var ms = new MemoryStream(protoBytes))
            {
                var deserialized = Serializer.Deserialize<UserLoginRequestProto>(ms);
            }

            watch.Stop();
            return Ok(new
            {
                Type = "Protobuf",
                SizeInBytes = protoBytes.Length,
                TimeInMilliseconds = watch.ElapsedMilliseconds
            });
        }
    }
}
