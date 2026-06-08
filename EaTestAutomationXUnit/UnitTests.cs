using EaFramework.Config;
using EaFramework.Driver;
namespace TestProject2
{
    public class Tests : IClassFixture<PlaywrightDriverInitializer>
    {
        private PlaywrightDriver _playwrightDriver;
        private PlaywrightDriverInitializer _playwrightDriverInitializer;
        private readonly TestSettings _testSettings;
        
        public Tests(PlaywrightDriverInitializer playwrightDriverInitializer)
        {
            _testSettings = ConfigReader.ReadConfig();
            _playwrightDriverInitializer = playwrightDriverInitializer;
            _playwrightDriver = new PlaywrightDriver(_testSettings, _playwrightDriverInitializer);
        }

        [Fact]
        public async Task Test1()
        {
            var page = await _playwrightDriver.Page;
            await page.GotoAsync(_testSettings.ApplicationUrl);
            await page.ClickAsync("text=Login");
            await page.GetByLabel("User Name").FillAsync("admin");
            await page.GetByLabel("Password").FillAsync("password");
        }
    }
}
