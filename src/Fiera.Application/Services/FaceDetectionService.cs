
using System.Drawing;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Fiera.Application.DTOs;
using Fiera.Application.Interfaces;

namespace Fiera.Application.Services;

public class FaceDetectionService : IFaceDetectionService
{
  private readonly ILogger<FaceDetectionService> _logger;
  private readonly string _cascadePath;

  public FaceDetectionService(
      ILogger<FaceDetectionService> logger,
      IConfiguration configuration)
  {
    _logger = logger;
    _cascadePath = configuration["FaceDetection:CascadePath"]
        ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "haarcascade_frontalface_default.xml");
  }

  public async Task<FaceDetectionResult> DetectFacesAsync(IFormFile imageFile)
  {
    if (imageFile == null || imageFile.Length == 0)
    {
      return new FaceDetectionResult
      {
        FaceDetected = false,
        NumberOfFaces = 0,
        Message = "Nessun file immagine fornito"
      };
    }

    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".bmp" };
    var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

    if (!allowedExtensions.Contains(extension))
    {
      return new FaceDetectionResult
      {
        FaceDetected = false,
        NumberOfFaces = 0,
        Message = "Formato file non supportato. Usa JPG, PNG o BMP"
      };
    }

    if (imageFile.Length > 10 * 1024 * 1024)
    {
      return new FaceDetectionResult
      {
        FaceDetected = false,
        NumberOfFaces = 0,
        Message = "Il file è troppo grande. Dimensione massima: 10MB"
      };
    }

    try
    {
      using var memoryStream = new MemoryStream();
      await imageFile.CopyToAsync(memoryStream);
      var imageBytes = memoryStream.ToArray();

      using var mat = new Mat();
      CvInvoke.Imdecode(imageBytes, ImreadModes.ColorRgb, mat);

      if (mat.IsEmpty)
      {
        return new FaceDetectionResult
        {
          FaceDetected = false,
          NumberOfFaces = 0,
          Message = "Impossibile caricare l'immagine"
        };
      }

      using var grayImage = new Mat();
      CvInvoke.CvtColor(mat, grayImage, ColorConversion.Bgr2Gray);
      CvInvoke.EqualizeHist(grayImage, grayImage);

      if (!File.Exists(_cascadePath))
      {
        _logger.LogError("Cascade file not found at {Path}", _cascadePath);
        return new FaceDetectionResult
        {
          FaceDetected = false,
          NumberOfFaces = 0,
          Message = "Errore: file haarcascade non trovato"
        };
      }

      using var cascade = new CascadeClassifier(_cascadePath);

      Rectangle[] faces;

      try
      {
        faces = cascade.DetectMultiScale(grayImage,minNeighbors:8);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error during face detection");
        return new FaceDetectionResult
        {
          FaceDetected = false,
          NumberOfFaces = 0,
          Message = "Errore durante la rilevazione dei volti"
        };
      }

      _logger.LogInformation("Detected {Count} faces in image {FileName}",
          faces.Length, imageFile.FileName);

      var faceCoordinates = faces.Select(face => new FaceCoordinate
      {
        X = face.X,
        Y = face.Y,
        Width = face.Width,
        Height = face.Height,
      }).ToList();

      return new FaceDetectionResult
      {
        FaceDetected = faces.Length > 0,
        NumberOfFaces = faces.Length,
        Faces = faceCoordinates,
        Message = faces.Length > 0
              ? $"Rilevat{(faces.Length == 1 ? "o" : "i")} {faces.Length} volt{(faces.Length == 1 ? "o" : "i")}"
              : "Nessun volto rilevato nell'immagine"
      };
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Errore durante la face detection per {FileName}", imageFile.FileName);

      return new FaceDetectionResult
      {
        FaceDetected = false,
        NumberOfFaces = 0,
        Message = $"Errore durante l'elaborazione: {ex.Message}"
      };
    }
  }
}