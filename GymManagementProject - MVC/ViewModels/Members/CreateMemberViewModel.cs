using GymManagementProject___MVC.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GymManagementProject___MVC.ViewModels.Members
{
    public class CreateMemberViewModel
    {
        /*
        IFormFile : Interface C#
        Represent a file uploaded by user and provides access to its info and content
        FileName --> Get the original name of the uploaded file
        Length --> Get the size in bytes
        ContentType --> Get The MIME TYPE [image/jpeg , application/pdf]
        OpenReadStream() --> Open a stream to read the uploaded file's content
        CopyToAsync() --> Copies the uploaded file content to another stream
        */
        [Required(ErrorMessage = "Profile photo is required")]
        [Display(Name = "Profile photo")]
        public IFormFile PhotoFile { get; set; } = default!;

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be between 3 and 50 characters")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email can not be longer than 100")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian number")]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date of birth is required")]
        [Display(Name = "Date of birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building number")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(50, ErrorMessage = "Street can not be longer than 50")]
        public string Street { get; set; } = default!;

        [Required(ErrorMessage = "City is required")]
        [StringLength(50, ErrorMessage = "City can not be longer than 50")]
        public string City { get; set; } = default!;
    }
}