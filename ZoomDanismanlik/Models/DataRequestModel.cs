using ZoomDanismanlik.Entities;

namespace ZoomDanismanlik.Models
{
    public class DataRequestModel
    {
        public static List<Service> Services { get; set; } = new List<Service>();
        public static About About { get; set; } = new About();
        public static List<Team> Teams { get; set; } = new List<Team>();
        public static SiteSetting SiteSetting { get; set; } = new SiteSetting();
        public static List<Blog> Blogs { get; set; } = new List<Blog>();
        public static List<Slider> Sliders { get; set; } = new List<Slider>();
        public static void ClearData()
        {
            Services=new List<Service>();
            About = null;
            Teams=new List<Team>();
            SiteSetting = null;
            Blogs=new List<Blog>();
            Sliders=new List<Slider>();
        }
    }
}
