namespace SpireSkeleton.Terminal.Rendering;

public static class AsciiArt
{
    public const string Title = @"
   ███████╗██████╗ ██╗██████╗ ███████╗    ███████╗██╗  ██╗███████╗██╗     ███████╗████████╗ ██████╗ ███╗   ██╗
   ██╔════╝██╔══██╗██║██╔══██╗██╔════╝    ██╔════╝██║ ██╔╝██╔════╝██║     ██╔════╝╚══██╔══╝██╔═══██╗████╗  ██║
   ███████╗██████╔╝██║██████╔╝█████╗      ███████╗█████╔╝ █████╗  ██║     █████╗     ██║   ██║   ██║██╔██╗ ██║
   ╚════██║██╔═══╝ ██║██╔══██╗██╔══╝      ╚════██║██╔═██╗ ██╔══╝  ██║     ██╔══╝     ██║   ██║   ██║██║╚██╗██║
   ███████║██║     ██║██║  ██║███████╗    ███████║██║  ██╗███████╗███████╗███████╗   ██║   ╚██████╔╝██║ ╚████║
   ╚══════╝╚═╝     ╚═╝╚═╝  ╚═╝╚══════╝    ╚══════╝╚═╝  ╚═╝╚══════╝╚══════╝╚══════╝   ╚═╝    ╚═════╝ ╚═╝  ╚═══╝";

    public const string Subtitle = "          --- A Terminal Card-Crawler in the Spire ---";

    public const string ThinDivider = "----------------------------------------------------------------------------------------------------";
    public const string ThickDivider = "====================================================================================================";

    public const string GameOverArt = @"
       ____    _    __  __ _____    _____     _______ ____
      / ___|  / \  |  \/  | ____|  / _ \ \   / / ____|  _ \
     | |  _  / _ \ | |\/| |  _|   | | | \ \ / /|  _| | |_) |
     | |_| |/ ___ \| |  | | |___  | |_| |\ V / | |___|  _ <
      \____/_/   \_\_|  |_|_____|  \___/  \_/  |_____|_| \_\";

    public const string VictoryArt = @"
     __     ___ ____ _____ ___  ____  __   __
     \ \   / /_ _/ ___|_   _/ _ \|  _ \\ \ / /
      \ \ / / | | |     | || | | | |_) |\ V /
       \ V /  | | |___  | || |_| |  _ <  | |
        \_/  |___\____| |_| \___/|_| \_\ |_|";

    public const char MapMarkerCombat = 'M';
    public const char MapMarkerElite = 'E';
    public const char MapMarkerBoss = 'B';
    public const char MapMarkerRest = 'R';
    public const char MapMarkerShop = '$';
    public const char MapMarkerTreasure = 'T';
    public const char MapMarkerEvent = '?';
    public const char MapMarkerUnknown = '.';
    public const char MapMarkerCurrent = '@';
}
