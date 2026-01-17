namespace Emulator.WebApi;

public class Data
{
    // POST "/"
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
        // ?action=buyGP&sku=gp_5&lang=En&expire=1672678109&sig=c33f23e63be449314f3fb9452d46133b
        { "buyGP", "CWSABuyRequest_gp" },
        // ?action=getBalance&expire=1672678144&sig=1bac73316f8ee52d9535a7ab1677b9d5
        { "getBalance", "CWSAUpdateBalanceRequest" },
        // ?action=getrating&type=1&expire=1672678319&sig=1e947768260efe66dfc90d7587727e8f
        { "getrating", "LoadRating" },
        // ?action=overview&user_id=2339224&notask=1&expire=1672678329&sig=31788e496234d6df11bec77cdd3ff153
        { "overview", "CarrierGUI_LoadInfo" },
        // ?action=gethosts&type=with_friends&version=1.6797&expire=1672678430&sig=b52c6a9b51cb1320d1bae7c159618db7
        { "gethosts", "HttpMasterServer_RequestHostList" },
        // ?action=profileLink&user_id=9808580&expire=1672680810&sig=d7d451112e93ce5aff75e12428a278d9
        { "profileLink", "CarrierGUI_CarrierOverall" },
        // ?action=weaponUnlock&weapon_index=5&expire=1663020033&sig=8c0417be12bf9febf4ef4439d912cb3b
        { "weaponUnlock", "UnlockWeapon_cr" },
        // "?action=premiumWeaponUnlock&weapon_index=0&rentOption=1&expire=1663020033&sig=8c0417be12bf9febf4ef4439d912cb3b
        { "premiumWeaponUnlock", "UnlockWeapon_gp" },
        { "", "" },
    };

    // POST "/adm.php"
    public static readonly IReadOnlyDictionary<string, string> mapPostQ = new Dictionary<
        string,
        string
    >()
    {
        // ?q=customization/player/main_load&expire=1672689954&sig=95cfb2212a1c707f90a60d78e178c3ce
        { "customization/player/main_load", "MasteringMainLoad" },
        // ?q=customization/player/load&expire=1672690638&sig=d185646774b0d8cf8ac170afa880159d
        { "customization/player/load", "LoadMasteringInfo" },
        // ?q=setting/getAwards&expire=1672690076&sig=b874cad025fc3cbd98c7971d4b20da17
        { "setting/getAwards", "AwardsManager_getAwards" },
        // ?q=setting/getSeasonAwardsPath&expire=1672690076&sig=ef1f168957d3fa519a5711e46e3d2ab5
        { "setting/getSeasonAwardsPath", "AwardsManager_getSeasonAwardsPath" },
        // ?q=customization/player/save_suits/11/0&expire=1672690241&sig=0c71e03d1c6f0d66b3dccdf85429c6d9
        { "customization/player/save_suits/11/0", "MasteringSaveSuits" },
        { "", "" },
    };

    // POST "/clans.php"
    public static readonly IReadOnlyDictionary<string, string> mapPostClans = new Dictionary<
        string,
        string
    >()
    {
        // ?action=list_clans&searchTerm=&topType=0&expire=1672678386&sig=12b80b3cd822e5dba6b19f036f0e14b1
        // ?action=list_clans&expire=1672678361&sig=f06a6534f9a9d3c7a4356b4715fd9428
        { "list_clans", "ListClan" },
        // ?action=clan_info&clan_id=13060&expire=1672680884&sig=4211fab6d69bab2ebab02f07b25ef415
        { "clan_info", "LoadDetailInfo" },
        // ?action=send_request&clan_id=343510&expire=1663020005&sig=f2ccbb53fb2fbad6e46afa0fcd184776
        { "send_request", "SendRequest" },
        { "", "" },
    };

    // GET "/adm.php"
    public static readonly IReadOnlyDictionary<string, string> mapGetQ = new Dictionary<
        string,
        string
    >()
    {
        // ?q=setting/getGlobals&platform=standalone
        // ?q=setting/getAchievementsEn&platform=standalone
        // ?q=setting/getAchievementsRu&platform=standalone
        // ?q=setting/getBankPackages&lang=Ru&platform=standalone
        // ?q=setting/getBankPackages&lang=En&platform=standalone
        { "setting/getAchievementsEn", "setting/getAchievementsEn" },
        { "setting/getAchievementsRu", "setting/getAchievementsRu" },
        { "setting/getBankPackages", "setting/getBankPackagesEn" },
        { "setting/getBoxesEn", "setting/getBoxesEn" },
        { "setting/getBoxesRu", "setting/getBoxesRu" },
        { "setting/getClanSkillsEn", "setting/getClanSkillsEn" },
        { "setting/getClanSkillsRu", "setting/getClanSkillsRu" },
        { "setting/getGlobals", "setting/getGlobals" },
        { "setting/getHintsEn", "setting/getHintsEn" },
        { "setting/getHintsRu", "setting/getHintsRu" },
        { "setting/getMaps", "setting/getMaps" },
        { "setting/getRoulette", "setting/getRoulette" },
        { "setting/getSkillsEn", "setting/getSkillsEn" },
        { "setting/getSkillsRu", "setting/getSkillsRu" },
        { "setting/getTaskEn", "setting/getTaskEn" },
        { "setting/getTaskRu", "setting/getTaskRu" },
        { "setting/getVersion", "setting/getVersion" },
        { "setting/getWeaponsEn", "setting/getWeaponsEn" },
        { "setting/getWeaponsRu", "setting/getWeaponsRu" },
    };
}
