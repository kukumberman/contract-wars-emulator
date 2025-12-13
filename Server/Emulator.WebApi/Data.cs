namespace Emulator.WebApi;

public class Data
{
    public static readonly IReadOnlyDictionary<string, string> mapAction = new Dictionary<
        string,
        string
    >()
    {
        // ?action=init&platform=standalone&version=1.6797&email=nathanaelschamberger21%40bune.pw&password=123&savePass=False&passHashed=False&expire=1765586070&sig=3d72b23c2d74fdf61fd5a4792a20
        { "init", "InitUser" },
        // ?action=recordfriends&user_id=6526165&firsttime=0&expire=1672689954&sig=902dc91707b94d1ccff22c6f73dab117
        { "recordfriends", "PassFriendList" },
        // ?action=load&expire=1672689954&sig=64a5ed6ef00a7ac660429615423f852b
        { "load", "LoadProfile" },
        // ?action=getAttempts&expire=1672689955&sig=085b9e30afa48c13c2db1a23cead8642
        { "getAttempts", "GetAttempts" },
        // ?action=keepalive&expire=1672690298&sig=607ba8ac38ab1b9e6977954cebd7140d
        { "keepalive", "StandaloneKeepaliveRequest" },
        // ?action=spinRoulette&expire=1672690009&sig=768884b1a58a5071d86a27e11c3619b8
        { "spinRoulette", "RouletteGetPrize" },
        // ?action=get_transactions&user_id=6526165&expire=1672690127&sig=2a05cc783acf3b8ef183fcd2ae4fa929
        { "get_transactions", "BankGUI_get_transactions" },
        // ?action=save&expire=1672690241&sig=64726cc1c70a185966fc58a16be2a2db
        { "save", "SaveProfile" },
        { "", "" },
    };

    public static readonly IReadOnlyDictionary<string, string> mapPostQ = new Dictionary<
        string,
        string
    >()
    {
        // ?q=customization/player/main_load&expire=1672689954&sig=95cfb2212a1c707f90a60d78e178c3ce
        { "customization/player/main_load", "MasteringMainLoad" },
        // ?q=setting/getAwards&expire=1672690076&sig=b874cad025fc3cbd98c7971d4b20da17
        { "setting/getAwards", "AwardsManager_getAwards" },
        // ?q=setting/getSeasonAwardsPath&expire=1672690076&sig=ef1f168957d3fa519a5711e46e3d2ab5
        { "setting/getSeasonAwardsPath", "AwardsManager_getSeasonAwardsPath" },
        // ?q=customization/player/save_suits/11/0&expire=1672690241&sig=0c71e03d1c6f0d66b3dccdf85429c6d9
        { "customization/player/save_suits/11/0", "MasteringSaveSuits" },
        { "", "" }
    };

    public static readonly IReadOnlyDictionary<string, string> mapGetQ = new Dictionary<
        string,
        string
    >()
    {
        /*
        { "setting/getGlobals", "" },
        { "setting/getMaps", "" },
        { "setting/getRoulette", "" },
        { "setting/getAchievementsRu", "" },
        { "setting/getBoxesRu", "" },
        { "setting/getClanSkillsRu", "" },
        { "setting/getHintsRu", "" },
        { "setting/getSkillsRu", "" },
        { "setting/getTaskRu", "" },
        { "setting/getWeaponsEn", "" },
        { "setting/getBankPackages", "" },
        */
    };
}
