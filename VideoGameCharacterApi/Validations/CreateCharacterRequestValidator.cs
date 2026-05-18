using FluentValidation;
using VideoGameCharacterApi.Dtos;

namespace VideoGameCharacterApi.Validations
{
    public class CreateCharacterRequestValidator : AbstractValidator<CreateCharacterRequest>
    {
        public CreateCharacterRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nama karakter tidak boleh kosong.")
                .MaximumLength(50).WithMessage("Nama maksimal 50 karakter.");

            RuleFor(x => x.Game)
                .NotEmpty().WithMessage("Nama game wajib diisi.");

            // Validasi File Gambar
            RuleFor(x => x.ImageFile)
                .Must(file => file == null || file.Length <= 2 * 1024 * 1024)
                .WithMessage("Ukuran gambar maksimal adalah 2MB.")
                .Must(file => file == null || IsValidExtension(file.FileName))
                .WithMessage("Format gambar harus .jpg, .jpeg, atau .png.");
        }

        private bool IsValidExtension(string fileName)
        {
            var extensions = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(fileName).ToLower();
            return extensions.Contains(ext);
        }
    }
}
