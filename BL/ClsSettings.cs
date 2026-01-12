using LapShop.Entities;

namespace LapShop;

public class ClsSettings : ISettings
{
    private readonly LapShopDbContext _Context;

    public ClsSettings()
    {
    }

    public ClsSettings(LapShopDbContext context)
    {
        _Context = context;
    }
    public TbSettings GetSettings()
    {
        try
        {
            var getSettings = _Context.TbSettings.FirstOrDefault();
            return getSettings;
        }
        catch
        {
            return new TbSettings();
        }
    }

    public bool SetSettings()
    {
        try
        {
            TbSettings tbSettings = new TbSettings();
            tbSettings.WebsiteName = " Our store Multikart";
            tbSettings.Logo = "/FrontEnd/assets/images/icon/logo/18.png";
            tbSettings.WebsiteDescription = @"Lorem Ipsum is simply dummy text of the 
            printing and typesetting industry. Lorem Ipsum has been the industry's 
            standard dummy text ever since the 1500s,";
            tbSettings.FaceBookLink = "https://www.facebook.com";
            tbSettings.TwitterLink = "https://twitter.com";
            tbSettings.InstgramLink = "https://www.instagram.com";
            tbSettings.YoutubeLink = "https://www.youtube.com";
            tbSettings.Middlepanner = "/FrontEnd/assets/images/parallax/28.jpg";
            _Context.TbSettings.Add(tbSettings);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
