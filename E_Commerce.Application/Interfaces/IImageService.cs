using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Application.Interfaces
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(Stream imageStream,string fileExtension, long fileLength, CancellationToken ct = default);

        Task DeleteImageAsync(string imageUrl,CancellationToken ct = default);
    }
}
