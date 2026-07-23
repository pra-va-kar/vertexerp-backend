namespace VertexERP.Service.Tag
{
    public class TagDTO
    {
        public string Title { get; set; }
    }
    public class TagResponse : TagDTO
    {
        public int Id { get; set; }
    }
}
