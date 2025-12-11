using Fiera.Application.DTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fiera.Application.Interfaces
{
  public interface IFaceDetectionService
  {
    Task<FaceDetectionResult> DetectFacesAsync(IFormFile imageFile);
  }

}
