namespace Flowka.App.Helpers;

/// <summary>
/// Font Awesome icon codes for use throughout the application.
/// Uses Font Awesome Free icons (Solid, Regular, and Brands variants).
/// </summary>
public static class FontAwesomeIcons
{
    // Font Family Names
    public const string Solid = "FASolid";
    public const string Regular = "FARegular";
    public const string Brands = "FABrands";

    // Navigation & UI
    public const string Home = "\uf015";
    public const string Dashboard = "\uf0e4";
    public const string Kanban = "\uf0ce"; // table-columns
    public const string Calendar = "\uf073";
    public const string CalendarDay = "\uf783";
    public const string CalendarPlus = "\uf271";
    public const string Notes = "\uf249"; // file-lines
    public const string StickyNote = "\uf249";
    public const string Tasks = "\uf0ae"; // tasks
    public const string CheckSquare = "\uf14a";
    public const string ListCheck = "\uf0ae";

    // Actions
    public const string Plus = "\uf067";
    public const string PlusCircle = "\uf055";
    public const string Edit = "\uf044"; // pen-to-square
    public const string PenToSquare = "\uf044";
    public const string Pencil = "\uf303";
    public const string NoteSticky = "\uf249";
    public const string MagnifyingGlass = "\uf002";
    public const string Xmark = "\uf00d";
    public const string RightFromBracket = "\uf2f5"; // sign-out
    public const string EllipsisVertical = "\uf142";
    public const string Trash = "\uf1f8";
    public const string TrashAlt = "\uf2ed";
    public const string Save = "\uf0c7";
    public const string Search = "\uf002";
    public const string Filter = "\uf0b0";
    public const string Sort = "\uf0dc";
    public const string SortUp = "\uf0de";
    public const string SortDown = "\uf0dd";
    public const string Close = "\uf00d"; // xmark
    public const string Times = "\uf00d";
    public const string Check = "\uf00c";
    public const string ChevronRight = "\uf054";
    public const string ChevronLeft = "\uf053";
    public const string ChevronDown = "\uf078";
    public const string ChevronUp = "\uf077";
    public const string ArrowLeft = "\uf060";
    public const string ArrowRight = "\uf061";
    public const string ArrowUp = "\uf062";
    public const string ArrowDown = "\uf063";
    public const string Refresh = "\uf021"; // arrows-rotate
    public const string Sync = "\uf2f1";
    public const string Ellipsis = "\uf142"; // ellipsis-vertical (three dots menu)
    public const string EllipsisH = "\uf141"; // ellipsis horizontal
    public const string Bars = "\uf0c9"; // hamburger menu
    public const string Grip = "\uf58d"; // grip-vertical for drag
    public const string GripLines = "\uf7a4";

    // User & Profile
    public const string User = "\uf007";
    public const string UserCircle = "\uf2bd";
    public const string Users = "\uf0c0";
    public const string UserPlus = "\uf234";
    public const string UserMinus = "\uf503";
    public const string SignOut = "\uf2f5"; // right-from-bracket (logout)
    public const string SignIn = "\uf2f6"; // right-to-bracket (login)
    public const string Key = "\uf084";
    public const string Lock = "\uf023";
    public const string Unlock = "\uf09c";

    // Settings & Config
    public const string Cog = "\uf013"; // gear
    public const string Gear = "\uf013";
    public const string Cogs = "\uf085"; // gears
    public const string Sliders = "\uf1de";
    public const string Palette = "\uf53f";
    public const string Language = "\uf1ab";
    public const string Globe = "\uf0ac";
    public const string Bell = "\uf0f3";
    public const string BellSlash = "\uf1f6";
    public const string Moon = "\uf186";
    public const string Sun = "\uf185";

    // Status & Priority
    public const string Circle = "\uf111";
    public const string CircleCheck = "\uf058";
    public const string CircleXmark = "\uf057";
    public const string CircleExclamation = "\uf06a";
    public const string CircleInfo = "\uf05a";
    public const string CircleQuestion = "\uf059";
    public const string TriangleExclamation = "\uf071"; // warning
    public const string Flag = "\uf024";
    public const string Star = "\uf005";
    public const string StarHalf = "\uf089";
    public const string Heart = "\uf004";
    public const string Thumbtack = "\uf08d"; // pin
    public const string Fire = "\uf06d"; // high priority
    public const string Bolt = "\uf0e7"; // urgent

    // Files & Media
    public const string File = "\uf15b";
    public const string FileAlt = "\uf15c";
    public const string FileImage = "\uf1c5";
    public const string FilePdf = "\uf1c1";
    public const string FileExport = "\uf56e";
    public const string FileImport = "\uf56f";
    public const string Download = "\uf019";
    public const string Upload = "\uf093";
    public const string Image = "\uf03e";
    public const string Images = "\uf302";
    public const string Camera = "\uf030";
    public const string Paperclip = "\uf0c6";
    public const string Link = "\uf0c1";
    public const string Unlink = "\uf127"; // link-slash
    public const string Copy = "\uf0c5";
    public const string Clipboard = "\uf328";
    public const string ClipboardCheck = "\uf46c";

    // Communication
    public const string Envelope = "\uf0e0";
    public const string EnvelopeOpen = "\uf2b6";
    public const string Comment = "\uf075";
    public const string Comments = "\uf086";
    public const string Message = "\uf27a"; // comment-dots
    public const string Share = "\uf064";
    public const string ShareNodes = "\uf1e0";

    // Social Media / Brands (use Brands font family)
    public const string Google = "\uf1a0";
    public const string Github = "\uf09b";
    public const string Spotify = "\uf1bc";
    public const string Twitter = "\uf099";
    public const string XTwitter = "\ue61b"; // new X logo
    public const string Instagram = "\uf16d";
    public const string Facebook = "\uf09a";
    public const string Discord = "\uf392";
    public const string LinkedIn = "\uf08c";
    public const string Youtube = "\uf167";

    // Media Controls (use Solid font family)
    public const string Play = "\uf04b";
    public const string Pause = "\uf04c";
    public const string ForwardStep = "\uf051";
    public const string BackwardStep = "\uf048";
    public const string Music = "\uf001";

    // Time & Date
    public const string Clock = "\uf017";
    public const string Hourglass = "\uf254";
    public const string HourglassStart = "\uf251";
    public const string HourglassHalf = "\uf252";
    public const string HourglassEnd = "\uf253";
    public const string Stopwatch = "\uf2f2";
    public const string History = "\uf1da";

    // Misc
    public const string Tag = "\uf02b";
    public const string Tags = "\uf02c";
    public const string Bookmark = "\uf02e";
    public const string Folder = "\uf07b";
    public const string FolderOpen = "\uf07c";
    public const string FolderPlus = "\uf65e";
    public const string Archive = "\uf187";
    public const string Box = "\uf466";
    public const string Boxes = "\uf468";
    public const string Lightbulb = "\uf0eb";
    public const string Rocket = "\uf135";
    public const string Trophy = "\uf091";
    public const string Smile = "\uf118";
    public const string Frown = "\uf119";
    public const string Meh = "\uf11a";
    public const string Info = "\uf129";
    public const string Question = "\uf128";
    public const string Exclamation = "\uf12a";
    public const string Ban = "\uf05e";
    public const string EyeSlash = "\uf070";
    public const string Eye = "\uf06e";
}
