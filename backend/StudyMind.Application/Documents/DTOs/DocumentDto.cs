
using StudyMind.Domain.Documents.Enums;

namespace StudyMind.Application.Documents.DTOs;

public sealed record DocumentDto(
    Guid Id,
    string FileName,
    string ContentType,
    long FileSize,
    DocumentStatus Status,
    DateTime UploadedAt
);
