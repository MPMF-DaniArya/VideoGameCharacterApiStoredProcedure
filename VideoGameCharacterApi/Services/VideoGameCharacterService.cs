using Dapper;
using System.Data;
using System.Runtime.ConstrainedExecution;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Services.Interfaces;

namespace VideoGameCharacterApi.Services;

public class VideoGameCharacterService(DapperContext context) : IVideoGameCharacterService
{
    public async Task<CharacterAllResponse> AddCharacterAsync(CreateCharacterRequest character, string? imagePath)
    {
        using var connection = context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("CharName", character.Name, DbType.String);
        parameters.Add("CharGame", character.Game, DbType.String);
        parameters.Add("CharDescription", (object?)character.Description ?? DBNull.Value, DbType.String);
        parameters.Add("CharImagePath", imagePath, DbType.String);

        var createdCharacter = await connection.QueryFirstOrDefaultAsync<CharacterAllResponse>(
            "SP_INSERT_NEW_CHARACTER",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        if (createdCharacter is null)
        {
            throw new Exception("Gagal menyimpan data karakter baru ke database");
        }

        if (!string.IsNullOrEmpty(createdCharacter.ImageUrl))
        {
            createdCharacter = createdCharacter with
            {
                ImageUrl = $"/images/{Path.GetFileName(createdCharacter.ImageUrl)}"
            };
        }
        return createdCharacter;
    }

    //public async Task<bool> DeleteCharacterAsync(int id)
    //{
    //    var characterToDelete = await context.Characters.FindAsync(id);
    //    if (characterToDelete is null)
    //        return false;

    //    // jika ada gambar char yang akan dihapus, hapus juga file fisiknya dari folder server
    //    if (!string.IsNullOrEmpty(characterToDelete.ImagePath))
    //    {
    //        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), characterToDelete.ImagePath);
    //        if (System.IO.File.Exists(fullPath))
    //        {
    //            System.IO.File.Delete(fullPath);
    //        }
    //    }

    //    context.Characters.Remove(characterToDelete);
    //    await context.SaveChangesAsync();

    //    return true;
    //}

    // get all dalam bentuk list
    //public async Task<List<CharacterResponse>> GetAllCharactersAsync()
    //    => await context.Characters.Select(c => new CharacterResponse
    //    {
    //        Id = c.Id,
    //        Name = c.Name,
    //        Game = c.Game,
    //        Role = c.Role,
    //        ImageUrl = c.ImagePath

    //    }).ToListAsync();

    // get all dengan pagination dan filter search
    //public async Task<PagedResult<CharacterResponse>> GetAllCharactersAsync(CharacterQueryParameters @params)
    //{
    //    // 1. Mulai dengan IQueryable
    //    var query = context.Characters.AsQueryable();

    //    // 2. LOGIKA SEARCHING (Pastikan bagian ini ada!)
    //    if (!string.IsNullOrWhiteSpace(@params.SearchQuery))
    //    {
    //        // Gunakan .ToLower() untuk pencarian yang lebih aman (opsional di SQL Server)
    //        var search = @params.SearchQuery.Trim().ToLower();

    //        query = query.Where(c => c.Name.ToLower().Contains(search) ||
    //                                 c.Game.ToLower().Contains(search));
    //    }

    //    // 3. Hitung totalCount SETELAH filter SearchQuery, tapi SEBELUM Pagination
    //    var totalCount = await query.CountAsync();

    //    // 4. Logika Pagination
    //    var characters = await query
    //        .OrderBy(c => c.Id) // Sangat disarankan ada OrderBy sebelum Skip/Take
    //        .Skip((@params.PageNumber - 1) * @params.PageSize)
    //        .Take(@params.PageSize)
    //        .ToListAsync();

    //    // 5. Lakukan MAPPING (Ubah List<Character> menjadi List<CharacterResponse>)
    //    var mappedCharacters = characters.Select(c => new CharacterResponse(
    //        c.Id,
    //        c.Name,
    //        c.Role,
    //        c.Game,
    //        c.ImagePath
    //    )).ToList();

    //    // 6. Sekarang masukkan 'mappedCharacters' ke PagedResult
    //    return new PagedResult<CharacterResponse>(
    //        mappedCharacters, // Gunakan hasil mapping, bukan variabel 'characters'
    //        totalCount,
    //        @params.PageNumber,
    //        @params.PageSize
    //    );
    //}

    // get all menggunakan sp
    public async Task<PagedResult<CharacterAllResponse>> GetAllCharactersAsync(CharacterQueryParameters @params)
    {
        using var connection = context.CreateConnection();

        var parameters = new DynamicParameters();
        parameters.Add("SearchQuery", @params.SearchQuery, DbType.String, ParameterDirection.Input);
        parameters.Add("PageNumber", @params.PageNumber, DbType.Int32, ParameterDirection.Input);
        parameters.Add("PageSize", @params.PageSize, DbType.Int32, ParameterDirection.Input);

        parameters.Add("TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

        var allCharacters = await connection.QueryAsync(
            "SP_GET_ALL_CHARACTERS",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        int totalCount = parameters.Get<int>("TotalCount");

        var mappedCharacters = allCharacters.Select(c => new CharacterAllResponse(
            c.Id,
            c.Name,
            c.Game,
            c.Description,
            $"/images/{Path.GetFileName(c.ImagePath)}"
        )).ToList();

        return new PagedResult<CharacterAllResponse>(
            mappedCharacters,
            totalCount,
            @params.PageNumber,
            @params.PageSize
            );
    }

    //public async Task<CharacterResponse?> GetCharacterByIdAsync(int id)
    //{
    //    if (id == 99)
    //    {
    //        throw new Exception("Error simulasi: ID 99 dilarang oleh sistem audit!");
    //    }

    //    var result = await context.Characters
    //        .Where(c => c.Id == id)
    //        .Select(c => new CharacterResponse
    //        (
    //            c.Id,
    //            c.Name,
    //            c.Role,
    //            c.Game,
    //            c.ImagePath)
    //        )
    //        .FirstOrDefaultAsync();

    //    return result;
    //}

    public async Task<CharacterResponse?> GetCharacterByIdAsync(int id)
    {
        using var connection = context.CreateConnection();

        // kamus penampung (dictionary) untuk membantu proses grouping di memori
        var characterDictionary = new Dictionary<int, CharacterResponse>();

        // Parameter Tuple terakhir (<CharacterResponse>) adalah bentuk akhir dari return per baris teks SQL.
        await connection.QueryAsync<CharacterResponse, SkillResponse, CharacterResponse>(
           "SP_GET_CHARACTER_BY_ID",
           (character, skill) =>
           {
               // cek apakah karakter ini sudah pernah dimasukkan kedalam dictionary sebelumnya?    
               if (!characterDictionary.TryGetValue(character.CharacterId, out var currentCharacter))
               {
                   character.ImageUrl = $"/images/{Path.GetFileName(character.ImageUrl)}";

                   currentCharacter = character;
                   characterDictionary.Add(currentCharacter.CharacterId, currentCharacter);
               }

               // jika baris data saat ini memiliki skill (bukan null karena left join), masukkan ke list masternya
               if(skill != null && skill.SkillId != 0)
               {
                   currentCharacter.Skills!.Add(skill);
               }

               return currentCharacter;
           },
           new { CharId = id },
           splitOn: "SkillId", // titik potong pemisah antara kolom table character dan kolom tabel skill
           commandType: CommandType.StoredProcedure
       );


        // Ambil karakter pertama dari dictionary, jika kosong otomatis mengembalikan null
        return characterDictionary.Values.FirstOrDefault();
    }

    public async Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequest character, string? imagePath)
    {
        using var connection = context.CreateConnection();

        var parameters = new DynamicParameters();

        parameters.Add("CharId", id, DbType.Int32);

        var isCharExisting = await connection.QueryFirstOrDefaultAsync<CharacterResponse>(
            "SP_GET_CHARACTER_BY_ID",
            parameters,
            commandType: CommandType.StoredProcedure
        );

        if (isCharExisting is null)
            return false;

        string finalImagePath = !string.IsNullOrEmpty(imagePath) ? imagePath : $"/Images/{Path.GetFileName(isCharExisting.ImageUrl)}";
        string finalDescription = !string.IsNullOrEmpty(character.Description) ? character.Description : isCharExisting.Description;

        var updatedParams = new DynamicParameters();

        updatedParams.Add("CharId", id, DbType.Int32);
        updatedParams.Add("CharName", character.Name, DbType.String);
        updatedParams.Add("CharGame", character.Game, DbType.String);
        updatedParams.Add("Description", finalDescription, DbType.String);
        updatedParams.Add("ImageUrl", finalImagePath, DbType.String);

        await connection.ExecuteAsync(
            "SP_UPDATE_CHARACTER_BY_ID",
            updatedParams,
            commandType : CommandType.StoredProcedure
        );

        return true;
    }
}
