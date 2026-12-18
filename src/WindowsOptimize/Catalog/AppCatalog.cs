using System.Collections.Generic;

namespace WindowsOptimize.Catalog
{
    public sealed class AppDef
    {
        public string Id;            // winget ID hoặc Store ID
        public string Name;
        public string Desc;
        public string Category;
        public string Source = "winget";   // winget | msstore
        public bool Popular;         // preset "Phổ biến"
        public bool PopularLtsc;     // chỉ đưa vào "Phổ biến" khi máy là LTSC (thiếu app Microsoft)
        public string AppxName;      // tên gói Appx (để biết đã cài, và gỡ khỏi danh sách chặn của Guard)
        public string MinVersion;    // app Store của Microsoft: bản trên máy thấp hơn = bản cũ (LTSC/Win10) → cài bản mới thay thế
        public bool AsUser;          // installer từ chối chạy bằng quyền admin → chạy bằng quyền user
    }

    /// <summary>
    /// Mọi ID đã được kiểm tra bằng `winget show --id ... -e` (11/2026).
    /// </summary>
    public static class AppCatalog
    {
        const string CBrowser = "Trình duyệt";
        const string CChat = "Liên lạc & điều khiển từ xa";
        const string CVn = "Gõ tiếng Việt";
        const string COffice = "Văn phòng & tài liệu";
        const string CMedia = "Âm thanh, video & đồ hoạ";
        const string CUtil = "Tiện ích";
        const string CDev = "Lập trình";
        const string CAi = "AI";
        const string CGame = "Game";
        const string CRuntime = "Thư viện hệ thống (runtime)";
        const string CMs = "Ứng dụng Microsoft (cho LTSC / cài lại)";

        static AppDef A(string cat, string id, string name, string desc, bool pop = false)
            => new AppDef { Category = cat, Id = id, Name = name, Desc = desc, Popular = pop };

        static AppDef S(string cat, string id, string name, string desc, string appx, bool popLtsc = false, string minVer = null)
            => new AppDef { Category = cat, Id = id, Name = name, Desc = desc, Source = "msstore", AppxName = appx, PopularLtsc = popLtsc, MinVersion = minVer };

        public static readonly List<AppDef> All = new List<AppDef>
        {
            // Trình duyệt
            A(CBrowser, "Google.Chrome", "Google Chrome", "Trình duyệt phổ biến nhất", pop: true),
            A(CBrowser, "Mozilla.Firefox", "Firefox", "Trình duyệt mã nguồn mở"),
            A(CBrowser, "Brave.Brave", "Brave", "Chặn quảng cáo sẵn"),
            A(CBrowser, "CocCoc.CocCoc", "Cốc Cốc", "Trình duyệt Việt, tải video"),

            // Liên lạc
            A(CChat, "VNGCorp.Zalo", "Zalo", "Nhắn tin", pop: true),
            A(CChat, "Telegram.TelegramDesktop", "Telegram", "Nhắn tin", pop: true),
            A(CChat, "Caprine.Caprine", "Caprine", "Messenger cho máy tính"),
            A(CChat, "Discord.Discord", "Discord", "Chat, gọi thoại cộng đồng"),
            A(CChat, "Zoom.Zoom", "Zoom", "Họp trực tuyến"),
            new AppDef { Category = CChat, Id = "Microsoft.Teams", Name = "Microsoft Teams", Desc = "Họp, học online", AppxName = "MSTeams" },
            A(CChat, "DucFabulous.UltraViewer", "UltraViewer", "Điều khiển máy từ xa", pop: true),
            A(CChat, "TeamViewer.TeamViewer", "TeamViewer", "Điều khiển máy từ xa"),
            A(CChat, "AnyDesk.AnyDesk", "AnyDesk", "Điều khiển máy từ xa"),

            // Gõ tiếng Việt
            A(CVn, "UniKey.UniKey", "UniKey", "Bộ gõ tiếng Việt", pop: true),
            A(CVn, "lamquangminh.EVKey", "EVKey", "Bộ gõ tiếng Việt nhẹ"),
            A(CVn, "Tuyenvm.OpenKey", "OpenKey", "Bộ gõ mã nguồn mở"),

            // Văn phòng
            A(COffice, "Microsoft.Office", "Microsoft 365 (Office)", "Word, Excel, PowerPoint..."),
            A(COffice, "TheDocumentFoundation.LibreOffice", "LibreOffice", "Bộ văn phòng miễn phí"),
            A(COffice, "Foxit.FoxitReader", "Foxit PDF Reader", "Đọc, ký PDF", pop: true),
            A(COffice, "SumatraPDF.SumatraPDF", "SumatraPDF", "Đọc PDF siêu nhẹ"),
            A(COffice, "Adobe.Acrobat.Reader.64-bit", "Adobe Acrobat Reader", "Đọc PDF"),
            A(COffice, "Notion.Notion", "Notion", "Ghi chú, quản lý công việc"),
            A(COffice, "Obsidian.Obsidian", "Obsidian", "Ghi chú Markdown"),
            A(COffice, "JohnMacFarlane.Pandoc", "Pandoc", "Chuyển đổi định dạng tài liệu"),
            A(COffice, "MiKTeX.MiKTeX", "MiKTeX", "LaTeX"),
            A(COffice, "UB-Mannheim.TesseractOCR", "Tesseract OCR", "Nhận dạng chữ trong ảnh"),

            // Media
            A(CMedia, "VideoLAN.VLC", "VLC", "Xem mọi định dạng video", pop: true),
            A(CMedia, "Daum.PotPlayer", "PotPlayer", "Trình xem video"),
            A(CMedia, "CodecGuide.K-LiteCodecPack.Standard", "K-Lite Codec Pack", "Bộ codec video"),
            new AppDef { Category = CMedia, Id = "Spotify.Spotify", Name = "Spotify", Desc = "Nghe nhạc", AsUser = true },
            A(CMedia, "OBSProject.OBSStudio", "OBS Studio", "Quay màn hình, livestream"),
            A(CMedia, "FxSound.FxSound", "FxSound", "Tăng chất lượng âm thanh"),
            A(CMedia, "Canva.Affinity", "Affinity", "Thiết kế đồ hoạ"),

            // Tiện ích
            A(CUtil, "7zip.7zip", "7-Zip", "Nén/giải nén", pop: true),
            A(CUtil, "M2Team.NanaZip", "NanaZip", "7-Zip giao diện Windows 11"),
            A(CUtil, "Microsoft.PowerToys", "PowerToys", "Bộ tiện ích của Microsoft"),
            A(CUtil, "voidtools.Everything", "Everything", "Tìm file tức thì"),
            A(CUtil, "ShareX.ShareX", "ShareX", "Chụp, quay màn hình"),
            A(CUtil, "QL-Win.QuickLook", "QuickLook", "Nhấn Space để xem nhanh file"),
            A(CUtil, "CodeSector.TeraCopy", "TeraCopy", "Copy file nhanh, kiểm tra lỗi"),
            A(CUtil, "AntibodySoftware.WizTree", "WizTree", "Xem cái gì chiếm ổ cứng"),
            A(CUtil, "RevoUninstaller.RevoUninstaller", "Revo Uninstaller", "Gỡ app sạch sẽ"),
            A(CUtil, "LocalSend.LocalSend", "LocalSend", "Gửi file qua Wi-Fi tới điện thoại"),
            A(CUtil, "Devolutions.UniGetUI", "UniGetUI", "Giao diện cập nhật mọi app"),
            A(CUtil, "Cloudflare.Warp", "Cloudflare WARP", "DNS 1.1.1.1 / VPN"),
            A(CUtil, "qBittorrent.qBittorrent", "qBittorrent", "Tải torrent"),
            A(CUtil, "Tonec.InternetDownloadManager", "IDM", "Tăng tốc tải file (có phí)"),
            A(CUtil, "Notepad++.Notepad++", "Notepad++", "Soạn thảo văn bản/code"),
            A(CUtil, "Rufus.Rufus", "Rufus", "Tạo USB cài Windows"),
            A(CUtil, "Ventoy.Ventoy", "Ventoy", "USB chứa nhiều file ISO"),
            A(CUtil, "CPUID.CPU-Z", "CPU-Z", "Thông tin phần cứng"),
            A(CUtil, "REALiX.HWiNFO", "HWiNFO", "Theo dõi nhiệt độ, phần cứng"),
            A(CUtil, "CrystalDewWorld.CrystalDiskInfo", "CrystalDiskInfo", "Sức khoẻ ổ cứng"),
            A(CUtil, "Ookla.Speedtest.Desktop", "Speedtest", "Đo tốc độ mạng"),
            A(CUtil, "Bitwarden.Bitwarden", "Bitwarden", "Quản lý mật khẩu"),
            A(CUtil, "BartoszCichecki.LenovoLegionToolkit", "Lenovo Legion Toolkit", "Chỉ cho laptop Lenovo Legion"),
            S(CUtil, "9NBLGGH1ZBKW", "Dynamic Theme", "Đổi hình nền Bing/Spotlight hằng ngày", "55888ChristopheLavalle.DynamicTheme"),

            // Lập trình
            A(CDev, "Microsoft.VisualStudioCode", "Visual Studio Code", "Trình soạn code"),
            A(CDev, "Google.Antigravity", "Antigravity", "IDE AI của Google"),
            A(CDev, "Git.Git", "Git", "Quản lý mã nguồn"),
            A(CDev, "GitHub.cli", "GitHub CLI", "Lệnh gh"),
            A(CDev, "GitHub.GitHubDesktop", "GitHub Desktop", "Git có giao diện"),
            A(CDev, "JesseDuffield.lazygit", "lazygit", "Git trong terminal"),
            new AppDef { Category = CDev, Id = "Microsoft.WindowsTerminal", Name = "Windows Terminal", Desc = "Terminal hiện đại", AppxName = "Microsoft.WindowsTerminal" },
            A(CDev, "Microsoft.PowerShell", "PowerShell 7", "PowerShell mới nhất"),
            A(CDev, "Starship.Starship", "Starship", "Prompt terminal đẹp"),
            A(CDev, "BurntSushi.ripgrep.MSVC", "ripgrep", "Tìm chữ trong code siêu nhanh"),
            A(CDev, "Python.Python.3.12", "Python 3.12", ""),
            A(CDev, "Python.Python.3.13", "Python 3.13", ""),
            A(CDev, "CondaForge.Miniforge3", "Miniforge (conda)", "Môi trường Python/khoa học dữ liệu"),
            A(CDev, "OpenJS.NodeJS.LTS", "Node.js LTS", ""),
            A(CDev, "Microsoft.DotNet.SDK.10", ".NET SDK 10", ""),
            A(CDev, "EclipseAdoptium.Temurin.21.JDK", "Java JDK 21 (Temurin)", ""),
            A(CDev, "EclipseAdoptium.Temurin.25.JDK", "Java JDK 25 (Temurin)", ""),
            A(CDev, "Oracle.MySQL", "MySQL", "Cơ sở dữ liệu"),
            A(CDev, "Oracle.MySQLWorkbench", "MySQL Workbench", "Quản lý MySQL"),
            A(CDev, "Docker.DockerDesktop", "Docker Desktop", "Container"),
            A(CDev, "Postman.Postman", "Postman", "Test API"),
            A(CDev, "JetBrains.Toolbox", "JetBrains Toolbox", "Cài IntelliJ, PyCharm..."),
            A(CDev, "Termius.Termius", "Termius", "SSH client"),
            A(CDev, "SoftwareFreedomConservancy.QEMU", "QEMU", "Giả lập máy ảo"),
            A(CDev, "Google.PlatformTools", "Android Platform Tools", "adb, fastboot"),
            S(CDev, "9PPGN2WM50QB", "ADB Explorer", "Quản lý file Android qua adb", "57163AlexSSB.ADBExplorer"),
            A(CDev, "UniversityOfWaikato.Weka", "Weka", "Khai phá dữ liệu / ML"),

            // AI
            A(CAi, "Anthropic.Claude", "Claude", "Trợ lý AI của Anthropic"),
            A(CAi, "Google.GoogleAppForDesktop", "Google app", "Tìm kiếm & Gemini (Alt+Space)"),

            // Game
            A(CGame, "Valve.Steam", "Steam", ""),
            A(CGame, "EpicGames.EpicGamesLauncher", "Epic Games", ""),
            S(CGame, "9MV0B5HZVK9Z", "Xbox", "Game Pass", "Microsoft.GamingApp"),
            A(CGame, "Microsoft.DirectX", "DirectX (bản cũ)", "Cho game đời cũ báo thiếu d3dx9"),

            // Runtime
            A(CRuntime, "Microsoft.VCRedist.2015+.x64", "Visual C++ 2015-2022 (x64)", "Nhiều app/game cần", pop: true),
            A(CRuntime, "Microsoft.VCRedist.2015+.x86", "Visual C++ 2015-2022 (x86)", "Nhiều app/game cần", pop: true),
            A(CRuntime, "Microsoft.DotNet.DesktopRuntime.8", ".NET Desktop Runtime 8", "", pop: true),
            A(CRuntime, "Microsoft.DotNet.DesktopRuntime.9", ".NET Desktop Runtime 9", ""),
            A(CRuntime, "Microsoft.DotNet.DesktopRuntime.10", ".NET Desktop Runtime 10", ""),
            A(CRuntime, "Oracle.JavaRuntimeEnvironment", "Java 8 (JRE)", "Cho app Java cũ"),

            // App Microsoft: LTSC không có sẵn, hoặc để cài lại nếu lỡ gỡ
            S(CMs, "9WZDNCRFJBH4", "Photos (Ảnh)", "", "Microsoft.Windows.Photos", popLtsc: true, minVer: "2024.0"),
            S(CMs, "9MZ95KL8MR0L", "Snipping Tool", "Chụp & quay màn hình", "Microsoft.ScreenSketch", popLtsc: true, minVer: "11.0"),
            S(CMs, "9WZDNCRFHVN5", "Calculator (Máy tính)", "", "Microsoft.WindowsCalculator", popLtsc: true, minVer: "11.0"),
            S(CMs, "9WZDNCRFHWKN", "Sound Recorder (Ghi âm)", "", "Microsoft.WindowsSoundRecorder", popLtsc: true, minVer: "11.0"),
            S(CMs, "9MSMLRH6LZF3", "Notepad", "", "Microsoft.WindowsNotepad", popLtsc: true, minVer: "11.0"),
            S(CMs, "9PCFS5B6T72H", "Paint", "", "Microsoft.Paint", popLtsc: true, minVer: "11.0"),
            S(CMs, "9WZDNCRFJ3PT", "Media Player", "", "Microsoft.ZuneMusic", popLtsc: true, minVer: "11.0"),
            S(CMs, "9WZDNCRFJBBG", "Camera", "", "Microsoft.WindowsCamera"),
            S(CMs, "9WZDNCRFJ3PR", "Clock (Đồng hồ)", "", "Microsoft.WindowsAlarms"),
            S(CMs, "9NBLGGH4QGHW", "Sticky Notes", "", "Microsoft.MicrosoftStickyNotes"),
            S(CMs, "9PMMSR1CGPWG", "HEIF Image Extension", "Mở ảnh .heic từ iPhone", "Microsoft.HEIFImageExtension", popLtsc: true),
            S(CMs, "9PG2DK419DRG", "WebP Image Extension", "", "Microsoft.WebpImageExtension", popLtsc: true),
            S(CMs, "9N4D0MSMP0PT", "VP9 Video Extension", "", "Microsoft.VP9VideoExtensions", popLtsc: true),
            S(CMs, "9NCTDW2W1BH8", "Raw Image Extension", "Ảnh RAW máy ảnh", "Microsoft.RawImageExtension"),
            S(CMs, "9MVZQVXJBQ9V", "AV1 Video Extension", "", "Microsoft.AV1VideoExtension", popLtsc: true),
        };
    }
}
