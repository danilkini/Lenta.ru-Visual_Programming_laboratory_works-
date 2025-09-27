using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lenta.ru
{
    public class Article
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public string Description { get; set; }
        public DateTime PubDate { get; set; }
        public string ImageUrl { get; set; }

        public override string ToString()
        {
            return Title;
        }
    }
}
