using System.ComponentModel.DataAnnotations;

namespace CommandService.Dtos
{
    public class CommandCreateDto
    {
        [Required]
        public string HowTo { get; set; } = string.Empty;
        [Required]
        public string CommandLine { get; set; } = string.Empty;
        
        /*The PlatformId is required since it is used to associate the command with a platform*/
        /*The PlatformId is required but since we get it from the route, we don't need to put it in the payload*/
        // [Required]
        // public int PlatformId { get; set; }
    }
}