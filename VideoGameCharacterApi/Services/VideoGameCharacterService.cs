//    using Microsoft.Data.SqlClient;
//using Microsoft.EntityFrameworkCore;
//using System.Data;
//using VideoGameCharacterApi.Data;
//using VideoGameCharacterApi.Dtos;
//using VideoGameCharacterApi.Models;
//using VideoGameCharacterApi.Services.Interfaces;

//namespace VideoGameCharacterApi.Services;

//public class VideoGameCharacterService(AppDbContext context) : IVideoGameCharacterService
//{
//    public async Task<CharacterAllResponse> AddCharacterAsync(CreateCharacterRequest character, string? imagePath)
//    {
//        var newCharacter = new Character
//        {
//            Name = character.Name,
//            Game = character.Game,
//            Role = character.Role,
//            ImagePath = imagePath
//        };

//        context.Characters.Add(newCharacter);
//        await context.SaveChangesAsync();

//        return new CharacterAllResponse
//        (
//           newCharacter.Id,
//           newCharacter.Name,
//           newCharacter.Game,
//           newCharacter.Role,
//           newCharacter.ImagePath
//        );
//    }

//    public async Task<bool> DeleteCharacterAsync(int id)
//    {
//        var characterToDelete = await context.Characters.FindAsync(id);
//        if (characterToDelete is null)
//            return false;

//        // jika ada gambar char yang akan dihapus, hapus juga file fisiknya dari folder server
//        if (!string.IsNullOrEmpty(characterToDelete.ImagePath))
//        {
//            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), characterToDelete.ImagePath);
//            if (System.IO.File.Exists(fullPath))
//            {
//                System.IO.File.Delete(fullPath);    
//            }
//        }

//        context.Characters.Remove(characterToDelete);
//        await context.SaveChangesAsync();

//        return true;
//    }

//    // get all dalam bentuk list
//    //public async Task<List<CharacterResponse>> GetAllCharactersAsync()
//    //    => await context.Characters.Select(c => new CharacterResponse
//    //    {
//    //        Id = c.Id,
//    //        Name = c.Name,
//    //        Game = c.Game,
//    //        Role = c.Role,
//    //        ImageUrl = c.ImagePath

//    //    }).ToListAsync();

//    // get all dengan pagination dan filter search
//    //public async Task<PagedResult<CharacterResponse>> GetAllCharactersAsync(CharacterQueryParameters @params)
//    //{
//    //    // 1. Mulai dengan IQueryable
//    //    var query = context.Characters.AsQueryable();

//    //    // 2. LOGIKA SEARCHING (Pastikan bagian ini ada!)
//    //    if (!string.IsNullOrWhiteSpace(@params.SearchQuery))
//    //    {
//    //        // Gunakan .ToLower() untuk pencarian yang lebih aman (opsional di SQL Server)
//    //        var search = @params.SearchQuery.Trim().ToLower();

//    //        query = query.Where(c => c.Name.ToLower().Contains(search) ||
//    //                                 c.Game.ToLower().Contains(search));
//    //    }

//    //    // 3. Hitung totalCount SETELAH filter SearchQuery, tapi SEBELUM Pagination
//    //    var totalCount = await query.CountAsync();

//    //    // 4. Logika Pagination
//    //    var characters = await query
//    //        .OrderBy(c => c.Id) // Sangat disarankan ada OrderBy sebelum Skip/Take
//    //        .Skip((@params.PageNumber - 1) * @params.PageSize)
//    //        .Take(@params.PageSize)
//    //        .ToListAsync();

//    //    // 5. Lakukan MAPPING (Ubah List<Character> menjadi List<CharacterResponse>)
//    //    var mappedCharacters = characters.Select(c => new CharacterResponse(
//    //        c.Id,
//    //        c.Name,
//    //        c.Role,
//    //        c.Game,
//    //        c.ImagePath
//    //    )).ToList();

//    //    // 6. Sekarang masukkan 'mappedCharacters' ke PagedResult
//    //    return new PagedResult<CharacterResponse>(
//    //        mappedCharacters, // Gunakan hasil mapping, bukan variabel 'characters'
//    //        totalCount,
//    //        @params.PageNumber,
//    //        @params.PageSize
//    //    );
//    //}

//    // get all menggunakan sp
//    public async Task<PagedResult<CharacterAllResponse>> GetAllCharactersAsync(CharacterQueryParameters @params)
//    {
//        // 1. Definisikan Parameter dengan tipe data yang eksplisit
//        var searchParam = new SqlParameter("@SearchQuery", SqlDbType.NVarChar, 100)
//        {
//            Value = (object?)@params.SearchQuery ?? DBNull.Value
//        };
//        var pageNumParam = new SqlParameter("@PageNumber", SqlDbType.Int) { Value = @params.PageNumber };
//        var pageSizeParam = new SqlParameter("@PageSize", SqlDbType.Int) { Value = @params.PageSize };

//        // 2. Parameter output untuk menangkap TotalCount dari SQL
//        var totalCountParam = new SqlParameter
//        {
//            ParameterName = "@TotalCount",
//            SqlDbType = SqlDbType.Int,
//            Direction = ParameterDirection.Output
//        };
         
//        // 3. Eksekusi SP
//        // Gunakan FromSqlRaw untuk mendapatkan data entitas secara efisien
//        var characters = await context.Characters.FromSqlRaw("EXEC sp_GetAllCharacters @SearchQuery, @PageNumber, @PageSize, @TotalCount OUTPUT", searchParam, pageNumParam, pageSizeParam, totalCountParam).ToListAsync();

//        // 4. Ambil hasil output
//        int totalCount = (int)(totalCountParam.Value ?? 0);

//        // 5. Mapping ke DTO    
//        var mappedCharacters = characters.Select(c => new CharacterAllResponse(
//            c.Id,
//            c.Name,
//            c.Role,
//            c.Game,
//            $"/images/{Path.GetFileName(c.ImagePath)}"
//            )).ToList();

//        return new PagedResult<CharacterAllResponse>(
//            mappedCharacters,
//            totalCount,
//            @params.PageNumber,
//            @params.PageSize
//            );
//    }

//    //public async Task<CharacterResponse?> GetCharacterByIdAsync(int id)
//    //{
//    //    if (id == 99)
//    //    {
//    //        throw new Exception("Error simulasi: ID 99 dilarang oleh sistem audit!");
//    //    }

//    //    var result = await context.Characters
//    //        .Where(c => c.Id == id)
//    //        .Select(c => new CharacterResponse
//    //        (
//    //            c.Id,
//    //            c.Name,
//    //            c.Role,
//    //            c.Game,
//    //            c.ImagePath)
//    //        )
//    //        .FirstOrDefaultAsync();

//    //    return result;
//    //}

//    public async Task<CharacterResponse?> GetCharacterByIdAsync(int id)
//    {
//        var idParam = new SqlParameter("@CharId", id);

//        var flatData = await context.Database
//        .SqlQueryRaw<CharacterSkillFlatDto>("EXEC dbo.SP_GETCHARACTERBYID @CharId", idParam)
//        .ToListAsync();

//        if (!flatData.Any()) return null;

//        // mapping & grouping (mengubah data flat menjadi hierarki)
//        var result = flatData.GroupBy(c => new { c.CharacterId, c.CharacterName, c.Role, c.Game, c.ImagePath })
//            .Select(group => new CharacterResponse(
//                group.Key.CharacterId,
//                group.Key.CharacterName,
//                group.Key.Role,
//                group.Key.Game,
//                $"/images/{Path.GetFileName(group.Key.ImagePath)}",
//                group.Where(x => x.SkillId.HasValue).Select(s => new SkillResponse(
//                    s.SkillId!.Value,
//                    s.SkillName!,
//                    s.DamageType!
//                )).ToList()
//            )).FirstOrDefault();

//        return result;
//    }

//    public async Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequest character)
//    {
//        var existingCharacter = await context.Characters.FindAsync(id);
//        if (existingCharacter is null)
//            return false;

//        existingCharacter.Name = character.Name;
//        existingCharacter.Game = character.Game;
//        existingCharacter.Role = character.Role;

//        await context.SaveChangesAsync();

//        return true;
//    }
//}
