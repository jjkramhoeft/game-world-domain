using static JJK.GW.Model.VocationId;

namespace JJK.GW.Model;

public sealed record Tool(
    string Id,
    string Name,
    IReadOnlyList<VocationId> Vocations)
{
    public static IReadOnlyList<Tool> All { get; } =
    [
        HeavyPlough,
        Sickle,
        Flail,
        Scythe,
        SpadeIron,
        BeeSkep,
        Billhook,
        ShepherdsCrook,
        IronShears,
        PlungeChurn,
        SeineNet,
        EelTrap,
        EelSpear,
        BoarSpear,
        FalconsHood,
        HuntingHorn,
        Longbow,
        FellingAxe,
        TwoManSaw,
        MinersIronAndHammer,
        WedgeCrowbarAndPick,
        Windlass,
        DiviningRod,
        QuarryWedges,
        QuarryPick,
        CrowbarAndSledge,
        LeadSaltPan,
        SaltRakeAndShovel,
        SaltBasket,
        Millstones,
        MillBillAndThrift,
        RotaryQuern,
        BakersPeel,
        KneadingTrough,
        MashTunAndMasher,
        BrewingKettle,
        AlembicAndCucurbit,
        Cleaver,
        PoleAxe,
        CharcoalClamp,
        CorrackAndLongShovel,
        LimeKiln,
        BloomeryFurnace,
        Bellows,
        Cupel,
        UnhairingKnifeAndBeam,
        TanPits,
        LunellumAndHerse,
        SpindleWhorlAndDistaff,
        Loom,
        CroppingShearsAndTeasels,
        Anvil,
        HammersAndTongs,
        CarpentersAxe,
        Adze,
        Auger,
        Plane,
        PoleLathe,
        PlumbRuleLevelAndSquare,
        CaulkingIronAndMallet,
        ClenchNailsAndRoves,
        MalletAndChisels,
        TreadwheelCrane,
        Lewis,
        Trowel,
        PottersWheel,
        PotteryKiln,
        StampsAndRoulettes,
        Blowpipe,
        Pontil,
        JacksAndShears,
        GrozingIron,
        RoundKnife,
        Awl,
        ShoemakersLast,
        ThimbleAndNeedle,
        TouchstoneAndTouchNeedles,
        CoinDies,
        DrawPlate,
        Graver,
        HessianCrucible,
        GrindingSlabAndMuller,
        MineverAndBristleBrushes,
        SilverStyle,
        TurnsAndBow,
        ScrewPlate,
        CoinBalance,
        JettonsAndCountingBoard,
        TallyStick,
        Steelyard,
        StandardYard,
        StandardBushel,
        HorseCollar,
        TwoWheeledCart,
        PackSaddle,
        SoundingLeadAndLine,
        MarinersCompass,
        MarinersAstrolabe,
        BlackJack,
        AleStake,
        FleamAndBleedingBowl,
        UroscopyFlask,
        MortarAndPestle,
        FoldingAlmanac,
        Cauldron,
        RoastingSpit,
        BoxwoodComb,
        Harp,
        PipeAndTabor,
        HurdyGurdy,
        MirrorInAnIvoryCase,
        Pomander,
        SealMatrix,
        KnightlySword,
        Spurs,
        MaceOfOffice,
        BillAndPike,
        MailShirt,
        Halberd,
        Caltrop,
        WatchmansHorn,
        HornLantern,
        FireHook,
        CenserAndIncenseBoat,
        Chalice,
        ShamansDrum,
        QuillPenAndPenknife,
        WaxTabletAndStylus,
        Pricker,
        Astrolabe,
        ArmillarySphere,
        SealsOfWax,
        BookOfConjurations,
        RuneStick,
        Athanor,
        ShewStone,
        GeomanticInstrument,
        WoodenShovel,
        Wheelbarrow,
        LepersClapper,
        AlmsBowl,
        PilgrimBadge,
        FalseDice,
        Picklock,
        BollockDagger,
        Falchion,
    ];

    public static Tool HeavyPlough => Make("heavyPlough", "Heavy plough", 2, [Farmer]);
    public static Tool Sickle => Make("sickle", "Sickle", 3, [Farmer]);
    public static Tool Flail => Make("flail", "Flail", 1, [Farmer]);
    public static Tool Scythe => Make("scythe", "Scythe", 2, [Farmer, Labourer]);
    public static Tool SpadeIron => Make("spadeIron", "Spade iron", 2, [Gardener, Labourer]);
    public static Tool BeeSkep => Make("beeSkep", "Bee skep", 3, [Gardener]);
    public static Tool Billhook => Make("billhook", "Billhook", 2, [Gardener, Forester]);
    public static Tool ShepherdsCrook => Make("shepherdsCrook", "Shepherd's crook", 3, [Herder]);
    public static Tool IronShears => Make("ironShears", "Iron shears", 2, [Herder, Tailor]);
    public static Tool PlungeChurn => Make("plungeChurn", "Plunge churn", 1, [Herder]);
    public static Tool SeineNet => Make("seineNet", "Seine net", 1, [Fisher]);
    public static Tool EelTrap => Make("eelTrap", "Eel trap", 1, [Fisher]);
    public static Tool EelSpear => Make("eelSpear", "Eel spear", 2, [Fisher]);
    public static Tool BoarSpear => Make("boarSpear", "Boar spear", 2, [Hunter]);
    public static Tool FalconsHood => Make("falconsHood", "Falcon's hood", 1, [Hunter]);
    public static Tool HuntingHorn => Make("huntingHorn", "Hunting horn", 3, [Hunter]);
    public static Tool Longbow => Make("longbow", "Longbow", 2, [Hunter, Soldier, Bandit]);
    public static Tool FellingAxe => Make("fellingAxe", "Felling axe", 3, [Forester]);
    public static Tool TwoManSaw => Make("twoManSaw", "Two-man saw", 1, [Forester, Carpenter]);
    public static Tool MinersIronAndHammer => Make("minersIronAndHammer", "Miner's iron and hammer", 3, [Miner]);
    public static Tool WedgeCrowbarAndPick => Make("wedgeCrowbarAndPick", "Wedge, crowbar and pick", 2, [Miner, Quarryman]);
    public static Tool Windlass => Make("windlass", "Windlass", 1, [Miner]);
    public static Tool DiviningRod => Make("diviningRod", "Divining rod", 1, [Miner, Seer]);
    public static Tool QuarryWedges => Make("quarryWedges", "Quarry wedges", 1, [Quarryman]);
    public static Tool QuarryPick => Make("quarryPick", "Quarry pick", 2, [Quarryman]);
    public static Tool CrowbarAndSledge => Make("crowbarAndSledge", "Crowbar and sledge", 1, [Quarryman]);
    public static Tool LeadSaltPan => Make("leadSaltPan", "Lead salt pan", 1, [Salter]);
    public static Tool SaltRakeAndShovel => Make("saltRakeAndShovel", "Salt rake and shovel", 1, [Salter]);
    public static Tool SaltBasket => Make("saltBasket", "Salt basket", 1, [Salter]);
    public static Tool Millstones => Make("millstones", "Millstones", 2, [Miller]);
    public static Tool MillBillAndThrift => Make("millBillAndThrift", "Mill bill and thrift", 1, [Miller]);
    public static Tool RotaryQuern => Make("rotaryQuern", "Rotary quern", 1, [Miller]);
    public static Tool BakersPeel => Make("bakersPeel", "Baker's peel", 2, [Baker]);
    public static Tool KneadingTrough => Make("kneadingTrough", "Kneading trough", 0, [Baker]);
    public static Tool MashTunAndMasher => Make("mashTunAndMasher", "Mash tun and masher", 1, [Brewer]);
    public static Tool BrewingKettle => Make("brewingKettle", "Brewing kettle", 1, [Brewer]);
    public static Tool AlembicAndCucurbit => Make("alembicAndCucurbit", "Alembic and cucurbit", 2, [Brewer, Alchemist]);
    public static Tool Cleaver => Make("cleaver", "Cleaver", 2, [Butcher]);
    public static Tool PoleAxe => Make("poleAxe", "Pole axe", 3, [Butcher]);
    public static Tool CharcoalClamp => Make("charcoalClamp", "Charcoal clamp", 0, [CharcoalBurner]);
    public static Tool CorrackAndLongShovel => Make("corrackAndLongShovel", "Corrack and long shovel", 1, [CharcoalBurner]);
    public static Tool LimeKiln => Make("limeKiln", "Lime kiln", 0, [CharcoalBurner, Mason]);
    public static Tool BloomeryFurnace => Make("bloomeryFurnace", "Bloomery furnace", 0, [Smelter]);
    public static Tool Bellows => Make("bellows", "Bellows", 2, [Smelter, Smith]);
    public static Tool Cupel => Make("cupel", "Cupel", 1, [Smelter, Jeweller]);
    public static Tool UnhairingKnifeAndBeam => Make("unhairingKnifeAndBeam", "Unhairing knife and beam", 1, [Tanner]);
    public static Tool TanPits => Make("tanPits", "Tan pits", 0, [Tanner]);
    public static Tool LunellumAndHerse => Make("lunellumAndHerse", "Lunellum and herse", 1, [Tanner]);
    public static Tool SpindleWhorlAndDistaff => Make("spindleWhorlAndDistaff", "Spindle, whorl and distaff", 2, [Weaver]);
    public static Tool Loom => Make("loom", "Loom", 1, [Weaver]);
    public static Tool CroppingShearsAndTeasels => Make("croppingShearsAndTeasels", "Cropping shears and teasels", 2, [Weaver]);
    public static Tool Anvil => Make("anvil", "Anvil", 3, [Smith]);
    public static Tool HammersAndTongs => Make("hammersAndTongs", "Hammers and tongs", 3, [Smith]);
    public static Tool CarpentersAxe => Make("carpentersAxe", "Carpenter's axe", 2, [Carpenter, Shipwright]);
    public static Tool Adze => Make("adze", "Adze", 2, [Carpenter, Shipwright]);
    public static Tool Auger => Make("auger", "Auger", 1, [Carpenter]);
    public static Tool Plane => Make("plane", "Plane", 1, [Carpenter]);
    public static Tool PoleLathe => Make("poleLathe", "Pole lathe", 0, [Carpenter]);
    public static Tool PlumbRuleLevelAndSquare => Make("plumbRuleLevelAndSquare", "Plumb rule, level and square", 2, [Carpenter, Mason]);
    public static Tool CaulkingIronAndMallet => Make("caulkingIronAndMallet", "Caulking iron and mallet", 1, [Shipwright]);
    public static Tool ClenchNailsAndRoves => Make("clenchNailsAndRoves", "Clench nails and roves", 0, [Shipwright]);
    public static Tool MalletAndChisels => Make("malletAndChisels", "Mallet and chisels", 2, [Mason]);
    public static Tool TreadwheelCrane => Make("treadwheelCrane", "Treadwheel crane", 0, [Mason]);
    public static Tool Lewis => Make("lewis", "Lewis", 1, [Mason]);
    public static Tool Trowel => Make("trowel", "Trowel", 2, [Mason]);
    public static Tool PottersWheel => Make("pottersWheel", "Potter's wheel", 2, [Potter]);
    public static Tool PotteryKiln => Make("potteryKiln", "Pottery kiln", 0, [Potter]);
    public static Tool StampsAndRoulettes => Make("stampsAndRoulettes", "Stamps and roulettes", 0, [Potter]);
    public static Tool Blowpipe => Make("blowpipe", "Blowpipe", 1, [Glassmaker]);
    public static Tool Pontil => Make("pontil", "Pontil", 0, [Glassmaker]);
    public static Tool JacksAndShears => Make("jacksAndShears", "Jacks and shears", 1, [Glassmaker]);
    public static Tool GrozingIron => Make("grozingIron", "Grozing iron", 2, [Glassmaker]);
    public static Tool RoundKnife => Make("roundKnife", "Round knife", 2, [Leatherworker]);
    public static Tool Awl => Make("awl", "Awl", 1, [Leatherworker]);
    public static Tool ShoemakersLast => Make("shoemakersLast", "Shoemaker's last", 1, [Leatherworker]);
    public static Tool ThimbleAndNeedle => Make("thimbleAndNeedle", "Thimble and needle", 1, [Tailor]);
    public static Tool TouchstoneAndTouchNeedles => Make("touchstoneAndTouchNeedles", "Touchstone and touch needles", 0, [Jeweller, Merchant]);
    public static Tool CoinDies => Make("coinDies", "Coin dies", 1, [Jeweller]);
    public static Tool DrawPlate => Make("drawPlate", "Draw plate", 0, [Jeweller]);
    public static Tool Graver => Make("graver", "Graver", 1, [Jeweller]);
    public static Tool HessianCrucible => Make("hessianCrucible", "Hessian crucible", 1, [Jeweller, Alchemist]);
    public static Tool GrindingSlabAndMuller => Make("grindingSlabAndMuller", "Grinding slab and muller", 0, [Artist]);
    public static Tool MineverAndBristleBrushes => Make("mineverAndBristleBrushes", "Minever and bristle brushes", 1, [Artist]);
    public static Tool SilverStyle => Make("silverStyle", "Silver style", 0, [Artist]);
    public static Tool TurnsAndBow => Make("turnsAndBow", "Turns and bow", 0, [Artificer]);
    public static Tool ScrewPlate => Make("screwPlate", "Screw plate", 1, [Artificer]);
    public static Tool CoinBalance => Make("coinBalance", "Coin balance", 3, [Merchant, Shopkeeper]);
    public static Tool JettonsAndCountingBoard => Make("jettonsAndCountingBoard", "Jettons and counting board", 1, [Merchant, Shopkeeper, Official, Scribe, Scholar]);
    public static Tool TallyStick => Make("tallyStick", "Tally stick", 1, [Merchant, Innkeeper, Official]);
    public static Tool Steelyard => Make("steelyard", "Steelyard", 2, [Merchant, Shopkeeper]);
    public static Tool StandardYard => Make("standardYard", "Standard yard", 1, [Shopkeeper, Official]);
    public static Tool StandardBushel => Make("standardBushel", "Standard bushel", 1, [Shopkeeper, Official]);
    public static Tool HorseCollar => Make("horseCollar", "Horse collar", 2, [Carter]);
    public static Tool TwoWheeledCart => Make("twoWheeledCart", "Two-wheeled cart", 2, [Carter]);
    public static Tool PackSaddle => Make("packSaddle", "Pack saddle", 1, [Carter]);
    public static Tool SoundingLeadAndLine => Make("soundingLeadAndLine", "Sounding lead and line", 1, [Sailor]);
    public static Tool MarinersCompass => Make("marinersCompass", "Mariner's compass", 2, [Sailor]);
    public static Tool MarinersAstrolabe => Make("marinersAstrolabe", "Mariner's astrolabe", 1, [Sailor]);
    public static Tool BlackJack => Make("blackJack", "Black jack", 2, [Innkeeper]);
    public static Tool AleStake => Make("aleStake", "Ale-stake", 2, [Innkeeper]);
    public static Tool FleamAndBleedingBowl => Make("fleamAndBleedingBowl", "Fleam and bleeding bowl", 3, [Healer]);
    public static Tool UroscopyFlask => Make("uroscopyFlask", "Uroscopy flask", 2, [Healer]);
    public static Tool MortarAndPestle => Make("mortarAndPestle", "Mortar and pestle", 3, [Healer, Alchemist]);
    public static Tool FoldingAlmanac => Make("foldingAlmanac", "Folding almanac", 0, [Healer, Seer]);
    public static Tool Cauldron => Make("cauldron", "Cauldron", 2, [Servant]);
    public static Tool RoastingSpit => Make("roastingSpit", "Roasting spit", 1, [Servant]);
    public static Tool BoxwoodComb => Make("boxwoodComb", "Boxwood comb", 2, [Servant, Courtesan]);
    public static Tool Harp => Make("harp", "Harp", 3, [Entertainer]);
    public static Tool PipeAndTabor => Make("pipeAndTabor", "Pipe and tabor", 2, [Entertainer]);
    public static Tool HurdyGurdy => Make("hurdyGurdy", "Hurdy-gurdy", 1, [Entertainer, Beggar]);
    public static Tool MirrorInAnIvoryCase => Make("mirrorInAnIvoryCase", "Mirror in an ivory case", 2, [Courtesan]);
    public static Tool Pomander => Make("pomander", "Pomander", 1, [Courtesan]);
    public static Tool SealMatrix => Make("sealMatrix", "Seal matrix", 1, [Noble, Official]);
    public static Tool KnightlySword => Make("knightlySword", "Knightly sword", 3, [Noble, Soldier]);
    public static Tool Spurs => Make("spurs", "Spurs", 2, [Noble]);
    public static Tool MaceOfOffice => Make("maceOfOffice", "Mace of office", 3, [Official]);
    public static Tool BillAndPike => Make("billAndPike", "Bill and pike", 2, [Soldier, Guard]);
    public static Tool MailShirt => Make("mailShirt", "Mail shirt", 1, [Soldier]);
    public static Tool Halberd => Make("halberd", "Halberd", 2, [Soldier, Guard]);
    public static Tool Caltrop => Make("caltrop", "Caltrop", 2, [Soldier, Bandit]);
    public static Tool WatchmansHorn => Make("watchmansHorn", "Watchman's horn", 2, [Guard]);
    public static Tool HornLantern => Make("hornLantern", "Horn lantern", 2, [Guard]);
    public static Tool FireHook => Make("fireHook", "Fire hook", 1, [Guard]);
    public static Tool CenserAndIncenseBoat => Make("censerAndIncenseBoat", "Censer and incense boat", 2, [Priest]);
    public static Tool Chalice => Make("chalice", "Chalice", 3, [Priest]);
    public static Tool ShamansDrum => Make("shamansDrum", "Shaman's drum", 2, [Priest]);
    public static Tool QuillPenAndPenknife => Make("quillPenAndPenknife", "Quill pen and penknife", 2, [Scribe]);
    public static Tool WaxTabletAndStylus => Make("waxTabletAndStylus", "Wax tablet and stylus", 1, [Scribe, Scholar]);
    public static Tool Pricker => Make("pricker", "Pricker", 0, [Scribe]);
    public static Tool Astrolabe => Make("astrolabe", "Astrolabe", 2, [Scholar, Seer]);
    public static Tool ArmillarySphere => Make("armillarySphere", "Armillary sphere", 3, [Scholar]);
    public static Tool SealsOfWax => Make("sealsOfWax", "Seals of wax", 1, [Mage]);
    public static Tool BookOfConjurations => Make("bookOfConjurations", "Book of conjurations", 2, [Mage]);
    public static Tool RuneStick => Make("runeStick", "Rune stick", 1, [Mage]);
    public static Tool Athanor => Make("athanor", "Athanor", 1, [Alchemist]);
    public static Tool ShewStone => Make("shewStone", "Shew-stone", 1, [Seer]);
    public static Tool GeomanticInstrument => Make("geomanticInstrument", "Geomantic instrument", 0, [Seer]);
    public static Tool WoodenShovel => Make("woodenShovel", "Wooden shovel", 1, [Labourer]);
    public static Tool Wheelbarrow => Make("wheelbarrow", "Wheelbarrow", 1, [Labourer]);
    public static Tool LepersClapper => Make("lepersClapper", "Leper's clapper", 1, [Beggar]);
    public static Tool AlmsBowl => Make("almsBowl", "Alms bowl", 1, [Beggar]);
    public static Tool PilgrimBadge => Make("pilgrimBadge", "Pilgrim badge", 2, [Beggar]);
    public static Tool FalseDice => Make("falseDice", "False dice", 2, [Thief]);
    public static Tool Picklock => Make("picklock", "Picklock", 1, [Thief]);
    public static Tool BollockDagger => Make("bollockDagger", "Bollock dagger", 2, [Thief, Bandit]);
    public static Tool Falchion => Make("falchion", "Falchion", 2, [Bandit]);

    public double EmblemWeight { get; init; } = 1;

    public string Description { get; init; } = DefaultTexts.Missing;

    public string Lore { get; init; } = DefaultTexts.Missing;

    private static Tool Make(string id, string name, double emblemWeight, VocationId[] vocations)
    {
        var (description, lore) = DefaultTexts.Of(DefaultTexts.Tools, id);
        return new(id, name, vocations) { EmblemWeight = emblemWeight, Description = description, Lore = lore };
    }
}
