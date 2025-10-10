using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;

namespace StarWars.Models
{
    public class BaseEntity:IBaseModel
    {
        private string _url;

        public int Id { get; set; } 

        public string Url
        {
            get => _url;
            set
            {
                _url = value;
                Id = int.TryParse(value?.Split('/')
                    .LastOrDefault(s => !string.IsNullOrEmpty(s)), out var id)
                    ? id
                    : 0;
            }
        }
    }
}
