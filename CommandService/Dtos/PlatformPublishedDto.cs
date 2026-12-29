namespace CommandService.Dtos
{
    /*1. DTOs (PlatformPublishedDto.cs & GenericEventDto.cs)
        Create these inside CommandService/Dtos:*/
    public class PlatformPublishedDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Event { get; set; } = string.Empty;
    }
}   