using Microsoft.AspNetCore.Mvc;
using QRCodeAPI.Models;
using QRCoder;

namespace QRCodeAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QRCodeController : ControllerBase
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        [HttpPost("generate")]
        public IActionResult GenerateQRCode(QRCodeRequest request)
        {
            QRCodeGenerator generator = new QRCodeGenerator();

            //QRCodeData data = new QRCodeData(request.Text, QRCodeGenerator.ECCLevel.Q);

            QRCodeData data = generator.CreateQrCode(
                request.Text,
                QRCodeGenerator.ECCLevel.Q);

            PngByteQRCode qrCode =
                new PngByteQRCode(data);

            byte[] qrCodeImage =
                qrCode.GetGraphic(10);

            return File(
                qrCodeImage, "image/png"
                );
        }

    }
}
