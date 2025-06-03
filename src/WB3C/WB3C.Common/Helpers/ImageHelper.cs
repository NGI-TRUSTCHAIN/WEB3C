using QRCoder;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace WB3C.Common.Helpers;

public static class ImageHelper
{
    public static Stream ToPng(this Stream stream)
    {
        try
        {
            using (var image = Image.Load(stream))
            {
                MemoryStream memoryStream = new MemoryStream();
                image.SaveAsPng(memoryStream);
                return memoryStream;
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error getting image", ex);
        }
    }

    public static byte[] GenerateQRCode(string text, Stream? logoStream)
    {
        using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
        {
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q))
            {
                using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
                {
                    byte[] byteQRCode = qrCode.GetGraphic(20);

                    if (logoStream == null)
                    {
                        return byteQRCode;
                    }

                    using (var qrCodeImage = Image.Load(byteQRCode))
                    {
                        // Load the logo
                        using (var logo = Image.Load(logoStream))
                        {
                            // Resize the logo (approximately 20% of the QR code size)
                            int logoSize = qrCodeImage.Width / 5;
                            logo.Mutate(x => x.Resize(new Size(logoSize, logoSize)));
                            logo.Mutate(x => x.BackgroundColor(Color.White));

                            // Overlay the logo at the center of the QR code
                            int x = (qrCodeImage.Width - logoSize) / 2;
                            int y = (qrCodeImage.Height - logoSize) / 2;
                            qrCodeImage.Mutate(ctx => ctx.DrawImage(logo, new Point(x, y), 1f));
                        }

                        using (MemoryStream ms = new MemoryStream())
                        {
                            qrCodeImage.SaveAsPng(ms);
                            return ms.ToArray();
                        }
                    }
                }
            }
        }
    }

    public static async Task<Stream> ToStreamAsync(this string imageUrl)
    {
        using HttpClient client = new HttpClient();
        HttpResponseMessage response = await client.GetAsync(imageUrl);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStreamAsync();
    }
}
