using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Services;
using VideoGameCharacterApi.Services.Interfaces;
using VideoGameCharacterApi.Validations;

namespace VideoGameCharacterApi.Controllers;

[Route("[controller]")]
[ApiController]
public class VideoGameCharactersController(IVideoGameCharacterService service) : BaseApiController
{
    [HttpGet]
    [Authorize(Roles = "Admin,Player")]
    public async Task<ActionResult<PagedResult<CharacterResponse>>> GetCharacters([FromQuery] CharacterQueryParameters @params)
    {
        var result = await service.GetAllCharactersAsync(@params);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Player")]
    public async Task<ActionResult<CharacterResponse>> GetCharacter(int id)
    {
        var character = await service.GetCharacterByIdAsync(id);
        return character is null ? NotFound(new
        {
            Message = $"Karakter dengan id {id} tidak ditemukan."
        }) : Ok(character);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CharacterResponse>> AddCharacter(
            [FromForm] CreateCharacterRequest request)
    {
        var validator = new CreateCharacterRequestValidator();

        var validationResult = await validator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            var errorMessages = validationResult.ToDictionary();

            return BadRequest(new
            {
                errors = errorMessages
            });
        }

        string? dbPath = null;

        // 1. proses gambar jika ada
        if (request.ImageFile is { Length: > 0 })
        {
            var extension = Path.GetExtension(request.ImageFile.FileName).ToLower();
            var folderName = Path.Combine("Resources", "Images");
            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

            if (!Directory.Exists(pathToSave)) Directory.CreateDirectory(pathToSave);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(pathToSave, fileName);

            dbPath = Path.Combine(folderName, fileName).Replace('\\', '/');

            using var stream = new FileStream(fullPath, FileMode.Create);
            await request.ImageFile.CopyToAsync(stream);
        }

        // 2. simpan ke database melalui Service
        // masukkan dbPath ke dalam logika pembuatan karakter di service
        var createdCharacter = await service.AddCharacterAsync(request, dbPath);

        return Ok(createdCharacter);
        //return CreatedAtAction(nameof(GetCharacter), new { id = createdCharacter.Id }, createdCharacter);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateCharacter(int id, [FromForm] UpdateCharacterRequest character)
    {
        var validator = new UpdateCharacterRequestValidator();

        var validationResult = await validator.ValidateAsync(character);

        if (!validationResult.IsValid)
        {
            var errorMessages = validationResult.ToDictionary();

            return BadRequest(new
            {
                errrors = errorMessages
            });
        }

        string? dbPath = null;

        if (character.ImageUrl is { Length: > 0 })
        {
            var extension = Path.GetExtension(character.ImageUrl.FileName).ToLower();
            var folderName = Path.Combine("Resources", "Images");
            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

            if (!Directory.Exists(pathToSave)) Directory.CreateDirectory(pathToSave);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(pathToSave, fileName);

            dbPath = Path.Combine(folderName, fileName).Replace('\\', '/');

            using var stream = new FileStream(fullPath, FileMode.Create);
            await character.ImageUrl.CopyToAsync(stream);
        }

        var updated = await service.UpdateCharacterAsync(id, character, dbPath);
        return updated ? NoContent() : NotFound("Character with the given Id was not found.");
    }


    //[HttpDelete("{id}")]
    //[Authorize(Roles = "Admin")]
    //public async Task<IActionResult> DeleteCharacter(int id)
    //{
    //    var deleted = await service.DeleteCharacterAsync(id);
    //    return deleted ? NoContent() : NotFound("Character with the given Id was not found.");
    //}

    //[HttpGet("download-pdf")]
    //[Authorize(Roles = "Admin")]
    //public async Task<IActionResult> DownloadPdf()
    //{
    //    var @params = new CharacterQueryParameters();

    //    var result = await service.GetAllCharactersAsync(@params);

    //    var pdfBytes = reportService.GenerateCharacterReport(result.Items);

    //    return File(pdfBytes, "application/pdf", "CharacterReport.pdf");
    //}
}
