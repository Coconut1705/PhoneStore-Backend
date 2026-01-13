using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
using System.Threading.Tasks;

namespace PhoneStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _environment;

        public UploadController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("image")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            // 1. Kiểm tra file có hợp lệ không
            if (file == null || file.Length == 0)
                return BadRequest("Vui lòng chọn file ảnh");

            // 2. Xác định đường dẫn đến thư mục wwwroot/images
            string webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string uploadsFolder = Path.Combine(webRootPath, "images");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // 3. TẠO TÊN FILE ĐỘC NHẤT & ÉP ĐUÔI .JPG (SỬA TẠI ĐÂY)
            // Lấy tên file gốc nhưng bỏ phần đuôi (.heif, .png...)
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);

            // Luôn gán đuôi là .jpg (Vì bên Flutter đã nén thành jpg rồi)
            // Việc này giúp tránh lỗi 404 do server chặn đuôi lại
            string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileNameWithoutExtension + ".jpg";

            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 4. Lưu file vật lý vào ổ cứng server
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // 5. Tạo URL để trả về cho Flutter
            // Lưu ý: Nếu bạn dùng Conveyor, hãy thay Request.Host bằng domain cứng nếu cần
            // Ví dụ: string domainUrl = "https://lastbrassboard24.conveyor.cloud";

            string baseUrl = $"{Request.Scheme}://{Request.Host}";
            string imageUrl = $"{baseUrl}/images/{uniqueFileName}";

            return Ok(new { url = imageUrl });
        }
    }
}