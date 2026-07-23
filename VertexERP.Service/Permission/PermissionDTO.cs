namespace VertexERP.Service.Permission
{
    public class PermissionViewDto
    {
        public string? RoleId { get; set; }
        public List<ResourceDto> Resources { get; set; }

    }

    public class ResourceDto : ICloneable
    {
        public ResourceDto(string name, List<ActionDto> actions)
        {
            Name = name;
            Value = name;
            IsSelected = false;
            Actions = actions;
        }

        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsSelected { get; set; }
        public List<ActionDto> Actions { get; set; }

        public object Clone()
        {
            return new
            {
                Name = Name,
                Value = Value,
                IsSelected = IsSelected,
                Actions = Actions.ToList(),
            };
        }
    }

    public class ResourceDtoList<T> : List<T>, ICloneable
    {
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
    public class ActionDto : ICloneable
    {
        public ActionDto(string name)
        {
            Name = name;
            Value = name;
            IsSelected = false;
        }
        public string Name { get; set; }
        public string Value { get; set; }
        public bool IsSelected { get; set; }

        public object Clone()
        {
            return (ActionDto)MemberwiseClone();
        }
    }

    public class ActionDtoList<T> : List<T>, ICloneable
    {
        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
