namespace JJK.GW.Model;

public sealed record Hairstyle(
    string Id,
    string Name,
    WornBy WornBy,
    string Description,
    string Lore)
{
    public static IReadOnlyList<Hairstyle> All { get; } =
    [
        LooseWithCirclet,
        SingleBackBraid,
        TwinLongPlaits,
        CrownBraid,
        KnottedTail,
        VeilAndWimple,
        NettedSideCoils,
        NapeKnot,
        TieredCurls,
        BluntBraidedWig,
        BeadedCornrows,
        OchrePlaits,
        ShavedHead,
        TallHeadwrap,
        PinnedHighKnot,
        TrailingCourtHair,
        FloweredBraid,
        WingedHorns,
        CroppedShort,
        HalfUpSideBraids,
        ShortCrop,
        BowlCrop,
        ChinLengthBob,
        Tonsure,
        LongAndLoose,
        Topknot,
        ShavedCrownWithSideBraids,
        BareScalp,
        WarriorBraids,
        OiledRinglets,
        CombedLongWithBraidedBeard,
        PatternShavedScalp,
        ClayAndBeadCrown,
        OiledLongHair,
        LongAndSweptBack,
        RingedBeardBraids,
        CurlyMop,
        WhiteTufts,
        PointedCap,
        CoarseCrest,
        RoughKnot,
        DenseCloseCrop,
        HardTieBack,
        Hairless,
        FlatSkullBraids,
        OiledSlickBack,
    ];

    public static class Ids
    {
        public const string LooseWithCirclet = "looseWithCirclet";
        public const string SingleBackBraid = "singleBackBraid";
        public const string TwinLongPlaits = "twinLongPlaits";
        public const string CrownBraid = "crownBraid";
        public const string KnottedTail = "knottedTail";
        public const string VeilAndWimple = "veilAndWimple";
        public const string NettedSideCoils = "nettedSideCoils";
        public const string NapeKnot = "napeKnot";
        public const string TieredCurls = "tieredCurls";
        public const string BluntBraidedWig = "bluntBraidedWig";
        public const string BeadedCornrows = "beadedCornrows";
        public const string OchrePlaits = "ochrePlaits";
        public const string ShavedHead = "shavedHead";
        public const string TallHeadwrap = "tallHeadwrap";
        public const string PinnedHighKnot = "pinnedHighKnot";
        public const string TrailingCourtHair = "trailingCourtHair";
        public const string FloweredBraid = "floweredBraid";
        public const string WingedHorns = "wingedHorns";
        public const string CroppedShort = "croppedShort";
        public const string HalfUpSideBraids = "halfUpSideBraids";
        public const string ShortCrop = "shortCrop";
        public const string BowlCrop = "bowlCrop";
        public const string ChinLengthBob = "chinLengthBob";
        public const string Tonsure = "tonsure";
        public const string LongAndLoose = "longAndLoose";
        public const string Topknot = "topknot";
        public const string ShavedCrownWithSideBraids = "shavedCrownWithSideBraids";
        public const string BareScalp = "bareScalp";
        public const string WarriorBraids = "warriorBraids";
        public const string OiledRinglets = "oiledRinglets";
        public const string CombedLongWithBraidedBeard = "combedLongWithBraidedBeard";
        public const string PatternShavedScalp = "patternShavedScalp";
        public const string ClayAndBeadCrown = "clayAndBeadCrown";
        public const string OiledLongHair = "oiledLongHair";
        public const string LongAndSweptBack = "longAndSweptBack";
        public const string RingedBeardBraids = "ringedBeardBraids";
        public const string CurlyMop = "curlyMop";
        public const string WhiteTufts = "whiteTufts";
        public const string PointedCap = "pointedCap";
        public const string CoarseCrest = "coarseCrest";
        public const string RoughKnot = "roughKnot";
        public const string DenseCloseCrop = "denseCloseCrop";
        public const string HardTieBack = "hardTieBack";
        public const string Hairless = "hairless";
        public const string FlatSkullBraids = "flatSkullBraids";
        public const string OiledSlickBack = "oiledSlickBack";
    }

    public static Hairstyle LooseWithCirclet => new(
        Ids.LooseWithCirclet, "Loose with circlet",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless, Race.Ids.Elf], HighestAge = 30, Married = false },
        Description: "Waist-length hair worn loose and uncovered, parted in the centre and combed smooth, held off the face by a narrow metal circlet or a wreath of fresh flowers.",
        Lore: "Loose hair says a girl is not yet married, and she wears it so for the last time on her wedding day. The circlet is whatever the house can afford: silver for a lord's daughter, a wreath of field flowers for a farmer's. Midlander wives say the wind in it is the thing they miss.");
    public static Hairstyle SingleBackBraid => new(
        Ids.SingleBackBraid, "Single back braid",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Northmen, Race.Ids.Midlanders, Race.Ids.GrassRiders, Race.Ids.Rainkeepers, Race.Ids.Swiftborn, Race.Ids.Amberbloods, Race.Ids.Brinefolk, Race.Ids.Duskreaders, Race.Ids.Flinchless, Race.Ids.Lanternkin, Race.Ids.Stillfaces, Race.Ids.Catfolk] },
        Description: "Long hair drawn straight back and plaited into one thick braid that hangs down the back to the waist, tied at the end with a plain cord.",
        Lore: "The braid of every working day: it keeps the hair out of the fire, the dough and the loom. A mother braids her daughter's until the girl can do it behind her own back, and that morning is counted the end of childhood. Among the Swiftborn the braid is also a calendar, read ring by ring.");
    public static Hairstyle TwinLongPlaits => new(
        Ids.TwinLongPlaits, "Twin long plaits",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless], LowestWealth = WealthLevel.Comfortable, HighestAge = 35 },
        Description: "Hair parted in the centre and worn in two very long plaits that hang in front of the shoulders to the hip, each bound in crossed ribbon.",
        Lore: "The longer the plaits, the less their owner has ever had to carry, and a rich townsman's daughter is not above a little false hair to reach the hip. The ribbons are a suitor's gift. A girl who binds her plaits in a new colour has given the town something to talk about.");
    public static Hairstyle CrownBraid => new(
        Ids.CrownBraid, "Crown braid",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Northmen, Race.Ids.Midlanders, Race.Ids.Flinchless], HighestWealth = WealthLevel.Comfortable },
        Description: "Two braids wound around the head like a band and pinned flat above the forehead, leaving the neck and ears bare.",
        Lore: "The farmers' crown: a wife pins her braids up when she has work to do, which is every day. It leaves the neck cool at the oven and gives the cattle nothing to chew. The Northmen say a woman with her braids up has no time for your story.");
    public static Hairstyle KnottedTail => new(
        Ids.KnottedTail, "Knotted tail",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Northmen] },
        Description: "Long hair pulled back and tied in a single knot at the back of the head, the loose tail falling to the shoulder blades, with a strip of coloured woven tape worked into the knot.",
        Lore: "The knot of the women of the cold coasts, tied the same way since before the Great Winter. The tape in it is woven at home on a small loom, and its pattern tells the farm. A woman reties the knot before she speaks at the assembly.");
    public static Hairstyle VeilAndWimple => new(
        Ids.VeilAndWimple, "Veil and wimple",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless], LowestWealth = WealthLevel.Common, Married = true },
        Description: "Hair fully hidden: a white linen cloth wrapped under the chin and around the throat, and a second white veil pinned over the top of the head and falling to the shoulders, so that only the face shows.",
        Lore: "A Midlander wife covers her hair on the morning after the wedding and does not show it out of doors again. The linen is her pride: bleached, starched and pinned afresh each day. A widow keeps the veil, and a wife who walks bareheaded to market is making a point.");
    public static Hairstyle NettedSideCoils => new(
        Ids.NettedSideCoils, "Netted side coils",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless], LowestWealth = WealthLevel.Rich },
        Description: "Hair plaited and coiled into a cylinder at each temple, each coil held in a net of gold wire set with small jewels, the two joined by a narrow band across the brow; a sheer veil hangs behind.",
        Lore: "A fashion of the courts that takes a maid an hour each morning. The gold nets are listed in a lady's marriage portion, pearl by pearl. Preachers call the coils horns, and the ladies answer by building them wider.");
    public static Hairstyle NapeKnot => new(
        Ids.NapeKnot, "Nape knot",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.SaltroadFolk, Race.Ids.Amberbloods, Race.Ids.Brinefolk, Race.Ids.Duskreaders, Race.Ids.Flinchless, Race.Ids.Lanternkin, Race.Ids.Stillfaces, Race.Ids.Catfolk] },
        Description: "Hair waved back from the forehead and gathered into a soft knot low at the nape, held by a cloth band wound twice around the head and by long pins of bone, ivory or gold.",
        Lore: "The plain knot of the warm coasts, worn by a fishwife and a magistrate's wife alike. Only the pins differ: wood, bone, ivory or gold. In the port towns a woman lends her pins to nobody, since a pin is the first thing to hand in a quarrel.");
    public static Hairstyle TieredCurls => new(
        Ids.TieredCurls, "Tiered curls",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.SaltroadFolk], LowestWealth = WealthLevel.Rich },
        Description: "A tall crest of tight curls built up in rows above the forehead with the help of false hair, the back hair plaited and coiled into a flat bun behind.",
        Lore: "It cannot be dressed by its wearer, and that is its meaning: a house that shows these curls keeps a hairdresser. The crest rose higher with each generation of the old river cities until it needed a wire frame. Half of it is other women's hair, bought by weight.");
    public static Hairstyle BluntBraidedWig => new(
        Ids.BluntBraidedWig, "Blunt braided wig",
        WornBy: new() { Races = [Race.Ids.SaltroadFolk], LowestWealth = WealthLevel.Comfortable },
        Description: "A shoulder-length black wig of many narrow braids and tight curls, cut straight at the ends and across the brow, worn over a shaved head, with a narrow band around the crown.",
        Lore: "In the hot river lands the head is shaved against heat and lice, and the wig is put on for company. A good one is a year's work of a wigmaker and is left by will. To come to a feast without it is to say that the host is not worth dressing for.");
    public static Hairstyle BeadedCornrows => new(
        Ids.BeadedCornrows, "Beaded cornrows",
        WornBy: new() { Races = [Race.Ids.Sunlanders, Race.Ids.Shoalfolk] },
        Description: "Hair braided close to the scalp in narrow raised rows that run back from the forehead in straight or curved lines, the ends hanging to the collarbone and finished with beads or small shells.",
        Lore: "The rows are braided by a kinswoman over a long afternoon, and the pattern is a message: it can say a village, an age set, a betrothal or a mourning. Sunlander children learn to read heads before they learn to count cattle. The Shoalfolk finish theirs with shell from the family's reef.");
    public static Hairstyle OchrePlaits => new(
        Ids.OchrePlaits, "Ochre plaits",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Sunlanders], LowestAge = 13 },
        Description: "Long hair in thick plaits coated in a paste of red ochre and butterfat, matte brick-red from root to tip and lengthened with goat hair; the skin of the neck and shoulders carries the same red sheen.",
        Lore: "A herder girl is given her first ochre when she comes of age, and renews it every morning with butterfat. The red is the colour of earth and of cattle, and it keeps off sun and flies. A woman without it is in mourning or far from her own herds.");
    public static Hairstyle ShavedHead => new(
        Ids.ShavedHead, "Shaved head",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.SaltroadFolk, Race.Ids.Sunlanders] },
        Description: "Head shaved clean or to dark stubble, the shape of the skull plain to see, set off by large earrings or a narrow brow band.",
        Lore: "A shaved head means different things in different country: a vow among the temple women, mourning among the herders, and plain good sense in the hot river towns, where a wig is kept for feast days. The razor is the same. Only the reason is asked about.");
    public static Hairstyle TallHeadwrap => new(
        Ids.TallHeadwrap, "Tall headwrap",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Sunlanders], Married = true },
        Description: "Hair hidden under a length of stiff patterned cloth wound and tied into a tall, wide, sculpted wrap that rises well above the head, the ears showing.",
        Lore: "A Sunlander wife ties her first wrap on the day she moves to her husband's compound, and the market reads her standing from its height and its cloth. Each town has its own fold. A wrap tied carelessly tells the whole market that something is wrong at home.");
    public static Hairstyle PinnedHighKnot => new(
        Ids.PinnedHighKnot, "Pinned high knot",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.CanalFolk] },
        Description: "Hair swept up into a tall knot high on the crown and fixed with long pins of gold, silver or jade, one pin hung with small pendants that sway.",
        Lore: "A Canal folk girl puts her hair up at the pinning rite in her fifteenth year, and from then on she is addressed as a woman. The pins are given by her mother's family. The pin with the swaying pendants was once for noblewomen only, and the wives of officials still count each other's.");
    public static Hairstyle TrailingCourtHair => new(
        Ids.TrailingCourtHair, "Trailing court hair",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.CanalFolk], LowestWealth = WealthLevel.Rich },
        Description: "Straight black hair never cut, worn loose down the back to the floor, parted in the centre, with shorter locks cut at cheek level to frame the face, and tied once low behind the shoulders.",
        Lore: "Hair that has never been cut and never been tied up for work: only a lady of a great house can keep it, and it takes two maids to wash. It is measured against her height each new year. The court poets of the Canal folk praise a woman's hair before they mention her face.");
    public static Hairstyle FloweredBraid => new(
        Ids.FloweredBraid, "Flowered braid",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Rainkeepers] },
        Description: "Oiled black hair in one long braid down the back, with a string of small white jasmine flowers coiled along its length.",
        Lore: "The jasmine is strung fresh each morning by the flower sellers who sit at every Rainkeeper temple gate. A husband who brings a string home has said all he needs to. By evening the flowers have browned, and the string is left at a shrine and not thrown away.");
    public static Hairstyle WingedHorns => new(
        Ids.WingedHorns, "Winged horns",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.GrassRiders], LowestWealth = WealthLevel.Comfortable, Married = true },
        Description: "Hair parted in the centre and pinned up in two broad flat arches, wider than the head, that reach out to the sides and down to the shoulders like horns, held by rows of silver clips, under a cap of silver filigree set with red coral; the ends hang in front in silver sleeves.",
        Lore: "A wife of the Grass riders wears her dowry on her head: the silver clips and the coral cap were weighed out when the marriage was agreed. The wings are said to be those of the bird that mothered the first clan. A woman takes them down only in mourning.");
    public static Hairstyle CroppedShort => new(
        Ids.CroppedShort, "Cropped short",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Hearthbloods, Race.Ids.Shoalfolk, Race.Ids.Flinchless, Race.Ids.Catfolk] },
        Description: "Hair cut short around the head at ear level with a straight fringe, uneven where it was cut with a knife.",
        Lore: "Hair cut with a knife, by its owner. On the ploughed lands a woman crops her hair when she takes up a spear, goes to sea or means not to be known. Among the Hearthbloods and the Shoalfolk it means nothing at all: long hair is only a thing that stays wet.");
    public static Hairstyle HalfUpSideBraids => new(
        Ids.HalfUpSideBraids, "Half-up side braids",
        WornBy: new() { Sex = Sex.Female, Races = [Race.Ids.Elf, Race.Ids.Midlanders], LowestWealth = WealthLevel.Comfortable },
        Description: "Long hair loose down the back, with a thin braid from each temple drawn back and joined behind the head, the ears showing.",
        Lore: "The two small braids keep the hair from the face and do nothing else, so the style belongs to those with no work that would dirty the rest: elven ladies and the daughters of great houses. Midlander girls copy it from tapestries and are told to put their hair up properly.");
    public static Hairstyle ShortCrop => new(
        Ids.ShortCrop, "Short crop",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Midlanders, Race.Ids.SaltroadFolk, Race.Ids.Hearthbloods, Race.Ids.Shoalfolk, Race.Ids.Amberbloods, Race.Ids.Brinefolk, Race.Ids.Duskreaders, Race.Ids.Flinchless, Race.Ids.Lanternkin, Race.Ids.Stillfaces, Race.Ids.Catfolk] },
        Description: "Hair cut short all over and combed forward onto the brow, the ears and neck clear, the face clean-shaven or with stubble.",
        Lore: "The soldier's cut of the warm coasts: nothing for an enemy to hold and nothing to keep clean. The soldiers of the Realm wore it, and the towns on the old roads still do. A man who lets it grow is in mourning, or wishes to be taken for a philosopher.");
    public static Hairstyle BowlCrop => new(
        Ids.BowlCrop, "Bowl crop",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless] },
        Description: "A straight fringe across the forehead and the hair cut to one length all round at the top of the ears, as if around a bowl, with the hair below that line cut very short.",
        Lore: "Cut at home, around a bowl, by whoever has the shears: no barber is paid for it. Every ploughboy has one. When the young men of a court took it up one year as a fashion, the peasants thought it the best joke of the reign.");
    public static Hairstyle ChinLengthBob => new(
        Ids.ChinLengthBob, "Chin-length bob",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless], LowestWealth = WealthLevel.Common },
        Description: "Hair cut level with the jaw, parted in the centre or with a short fringe, the ends curled under.",
        Lore: "The cut of a man who sits to work: a clerk, a page, a townsman with a counting board. The ends are curled under with a hot iron by those who can afford a barber. Soldiers call it a wife's haircut and wear it themselves as soon as they are paid off.");
    public static Hairstyle Tonsure => new(
        Ids.Tonsure, "Tonsure",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Midlanders, Race.Ids.Flinchless], Vocations = [Vocation.Ids.Priest, Vocation.Ids.Scribe] },
        Description: "The crown shaved bare, leaving a ring of short hair around the head.",
        Lore: "The crown is shaved when a man enters the temple, by the hands of the one who receives him, and is kept shaved for life. It marks a man who is under the temple's law and not the lord's, which has saved more than one clerk from the gallows. A tonsure allowed to grow over is a vow given up.");
    public static Hairstyle LongAndLoose => new(
        Ids.LongAndLoose, "Long and loose",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Northmen, Race.Ids.Midlanders, Race.Ids.Swiftborn, Race.Ids.Amberbloods, Race.Ids.Brinefolk, Race.Ids.Duskreaders, Race.Ids.Flinchless, Race.Ids.Lanternkin, Race.Ids.Stillfaces, Race.Ids.Catfolk] },
        Description: "Hair grown past the shoulders and combed back, loose or tied at the nape with a thong, worn with a full beard.",
        Lore: "The Northmen hold that a man's strength is in his hair, and comb it every day to show that they deserve it. A thrall's hair is cut. Farmers and hunters of the forest edge wear it long for a plainer reason: there is nobody for a week's walk who owns shears.");
    public static Hairstyle Topknot => new(
        Ids.Topknot, "Topknot",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.CanalFolk] },
        Description: "Long uncut hair drawn up and tied in a tight knot on the crown, fixed with a single pin, the face and neck clear.",
        Lore: "A Canal folk man never cuts his hair, which is his parents' gift, and binds it up at the capping rite in his twentieth year. An official wears his cap of rank over it. To cut off a man's topknot is a punishment written in the law, one step below exile.");
    public static Hairstyle ShavedCrownWithSideBraids => new(
        Ids.ShavedCrownWithSideBraids, "Shaved crown with side braids",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.GrassRiders] },
        Description: "The crown shaved, a short tuft left on the forehead, and the remaining hair at the sides plaited into a braid behind each ear.",
        Lore: "The cut of the Grass riders, made with the same knife that gelds the colts. Each clan leaves the forelock a little differently, and scouts read it at a distance. A boy's crown is first shaved on the day he rides alone.");
    public static Hairstyle BareScalp => new(
        Ids.BareScalp, "Bare scalp",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.SaltroadFolk, Race.Ids.Sunlanders] },
        Description: "Head and face shaved clean, the scalp smooth.",
        Lore: "The priests of the hot lands shave every third day, so that nothing unclean is carried before a god, and labourers shave because the sun asks it. A bare scalp oiled until it shines is a point of pride. A wig waits at home for the feast days.");
    public static Hairstyle WarriorBraids => new(
        Ids.WarriorBraids, "Warrior braids",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Sunlanders], HighestAge = 35 },
        Description: "Shoulder-length hair woven into many thin braids, coloured red with ochre and drawn back from the face.",
        Lore: "A young Sunlander herder grows his hair when he joins the warriors of his age set, and reddens it with ochre. His mother shaves it off on the day the set become elders, and he is expected to weep. Until then no blade but hers may touch it.");
    public static Hairstyle OiledRinglets => new(
        Ids.OiledRinglets, "Oiled ringlets",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.SaltroadFolk], LowestWealth = WealthLevel.Comfortable },
        Description: "Shoulder-length black hair, oiled and set in rows of tight ringlets held by a band around the brow, with a long squared beard curled the same way.",
        Lore: "The old river cities set their beards in rows of curls before the Ashen Years, and their statues show it. It takes a barber, hot irons and scented oil, and a man of standing has it done every week. An untended beard there means a man is ruined or grieving.");
    public static Hairstyle CombedLongWithBraidedBeard => new(
        Ids.CombedLongWithBraidedBeard, "Combed long with braided beard",
        WornBy: new() { Sex = Sex.Male, Races = [Race.Ids.Northmen] },
        Description: "Hair grown past the shoulders and combed smooth straight back from the brow, with a full beard plaited into two braids.",
        Lore: "A Northman combs his hair every morning and braids his beard before he goes among other men. The comb hangs at his belt beside the knife and is buried with him. To pull a man's beard is an insult the law prices above a broken arm.");
    public static Hairstyle PatternShavedScalp => new(
        Ids.PatternShavedScalp, "Pattern-shaved scalp",
        WornBy: new() { Races = [Race.Ids.Sunlanders] },
        Description: "Tightly coiled black hair cropped close to the scalp, with lines and curved bands shaved into it down to the skin.",
        Lore: "The lines are cut with a razor by the barber of the age set, and each set has its own. A stranger's head tells a Sunlander his people, his village and how long ago he was a boy. The pattern is renewed at every new moon and changed only when the wearer's standing changes.");
    public static Hairstyle ClayAndBeadCrown => new(
        Ids.ClayAndBeadCrown, "Clay and bead crown",
        WornBy: new() { Races = [Race.Ids.Sunlanders], LowestWealth = WealthLevel.Comfortable },
        Description: "Tightly coiled hair worked with clay into a smooth, matte, raised mass on the crown of the head, set with rows of coloured beads.",
        Lore: "The clay is worked in over many days and worn for a season. It belongs to elders and title-holders, who sleep on a wooden neck rest to keep it whole. The beads are added one at a time, each for a thing done, and the oldest heads are heavy with them.");
    public static Hairstyle OiledLongHair => new(
        Ids.OiledLongHair, "Oiled long hair",
        WornBy: new() { Races = [Race.Ids.Rainkeepers, Race.Ids.Twofold] },
        Description: "Long black hair, straight or wavy, glossy with oil, combed back from the brow and falling loose past the shoulders.",
        Lore: "Rainkeepers oil the hair every morning, and a child's is oiled by its grandmother with a blessing. Hair is cut only as an offering: a pilgrim leaves it at the temple. The Twofold wear the same long hair before and after the Turning, which gives an outsider one clue fewer.");
    public static Hairstyle LongAndSweptBack => new(
        Ids.LongAndSweptBack, "Long and swept back",
        WornBy: new() { Races = [Race.Ids.Elf] },
        Description: "Long straight hair to the middle of the back, combed back from a smooth brow and tucked behind the ears so that the whole ear shows, the face beardless.",
        Lore: "Elves wear the hair so that the ear shows: to cover it is to hide what one is. The hair is cut once, at the end of childhood, and the lock is buried under a sapling. Nothing is worn in it that would catch the light.");
    public static Hairstyle RingedBeardBraids => new(
        Ids.RingedBeardBraids, "Ringed beard braids",
        WornBy: new() { Races = [Race.Ids.Dwarf] },
        Description: "A full beard plaited into three thick braids, each bound with metal rings, and the hair of the head drawn back into one heavy plait.",
        Lore: "A Dwarf's beard is a record that any other Dwarf can read: the rings give clan, craft and standing. The first ring is hammered on at the end of the apprenticeship, by the master. A beard shorn by judgement of the hold grows back, and the shame does not.");
    public static Hairstyle CurlyMop => new(
        Ids.CurlyMop, "Curly mop",
        WornBy: new() { Races = [Race.Ids.Halfling] },
        Description: "Thick, springy curls cut short enough to clear the collar, falling over the brow and around the ears.",
        Lore: "Halfling hair does as it likes, and Halflings let it. It is cut at the kitchen door a few times a year, and the cuttings go on the garden. A Halfling with tidy hair is suspected of ambition.");
    public static Hairstyle WhiteTufts => new(
        Ids.WhiteTufts, "White tufts",
        WornBy: new() { Races = [Race.Ids.Gnome] },
        Description: "Fine hair standing out in tufts above the ears and at the back of the head, thin on the crown.",
        Lore: "Gnome hair whitens before thirty and thins on the crown soon after, and the tufts that are left stand out whatever is done with them. Gnomes take the white as the mark of a finished apprenticeship. They say the thinking wears the hair away from the inside.");
    public static Hairstyle PointedCap => new(
        Ids.PointedCap, "Pointed cap",
        WornBy: new() { Races = [Race.Ids.Gnome] },
        Description: "Hair hidden under a soft pointed cap of felt pulled down to the tops of the ears, a few tufts showing at the temples.",
        Lore: "The cap keeps the hair out of the lens and the lamp flame, and a Gnome at the bench is never without it. Its colour is the workshop's. A master gives a new cap with the first paid commission, and the old one is kept in a drawer for life.");
    public static Hairstyle CoarseCrest => new(
        Ids.CoarseCrest, "Coarse crest",
        WornBy: new() { Races = [Race.Ids.Orc] },
        Description: "The sides of the head shaved bare and a strip of coarse hair, a hand wide, standing up stiffly from the brow to the nape.",
        Lore: "An Orc shaves the sides before a raid, so that a blow to the head shows and can be boasted of. The crest is stiffened with fat and ash. A chief's stands highest, and a warrior who has been beaten cuts his own down before anyone can say it.");
    public static Hairstyle RoughKnot => new(
        Ids.RoughKnot, "Rough knot",
        WornBy: new() { Races = [Race.Ids.Orc] },
        Description: "Coarse hair dragged back and tied in a rough knot at the back of the crown with a strip of hide, loose strands escaping.",
        Lore: "The knot of an Orc with work to do: hair dragged back and tied with whatever strip of hide is to hand. It is worn in the camp, on the herd trail and at the forge. The crest is for war, and the knot is for all the days between.");
    public static Hairstyle DenseCloseCrop => new(
        Ids.DenseCloseCrop, "Dense close crop",
        WornBy: new() { Races = [Race.Ids.Hoarkin] },
        Description: "Fine, very dense hair cut to a finger's length all over the head, lying as close and even as a pelt.",
        Lore: "Hoarkin hair grows as thick as a pelt and is cut twice a year, at the turn of the light. The cuttings are saved and felted into the lining of a child's first boots. They never let it grow long: wet hair freezes, and a Hoarkin does not notice until it breaks.");
    public static Hairstyle HardTieBack => new(
        Ids.HardTieBack, "Hard tie-back",
        WornBy: new() { Races = [Race.Ids.Widegaze] },
        Description: "Hair scraped straight back from the brow and temples and bound tight at the nape, with no fringe and no loose strand anywhere near the eyes.",
        Lore: "Nothing may cross a Widegaze's eyes, so the hair is bound back before a child can walk and kept so for life. A loose strand is seen to as others would see to grit in the eye. To cut the tie of a sentry is counted the same as blinding him for the hour.");
    public static Hairstyle Hairless => new(
        Ids.Hairless, "Hairless",
        WornBy: new() { Races = [Race.Ids.Noonfolk] },
        Description: "No hair at all: a smooth bare scalp without stubble, and no eyebrows.",
        Lore: "Noonfolk grow no hair anywhere, and find the hair of other peoples a little animal. The bare scalp is oiled against cracking and takes the sun like the back and the shoulders. A hat is for the sick.");
    public static Hairstyle FlatSkullBraids => new(
        Ids.FlatSkullBraids, "Flat skull braids",
        WornBy: new() { Races = [Race.Ids.Boughwalkers] },
        Description: "Black hair braided in tight narrow rows flat against the skull, the ends tucked under and sewn down, with nothing hanging and no ornament.",
        Lore: "The braids are sewn down so that no twig can take hold: a Boughwalker caught by the hair forty feet up does not get a second lesson. Kin rebraid each other every nine days. Ornament in the hair is for the dead, who no longer climb.");
    public static Hairstyle OiledSlickBack => new(
        Ids.OiledSlickBack, "Oiled slick-back",
        WornBy: new() { Races = [Race.Ids.Bitterbloods] },
        Description: "Black hair combed straight back from the brow and held flat to the skull with oil, ending at the nape.",
        Lore: "The oil is pressed from a bitter seed that only the Bitterbloods handle with bare hands, and it keeps lice, flies and strangers away. The hair is slicked each morning with two fingers. They say a loose lock is the first sign of a careless brewer.");
}
