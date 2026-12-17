using BaseLib.Patches.Content;
using BaseLib.Utils;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using TheRailgun2.TheRailgun2Code.Character;
using TheRailgun2.TheRailgun2Code.Powers;

namespace TheRailgun2.TheRailgun2Code.Cards;

[Pool(typeof(EventCardPool))]
public class MagneticMovement : TheRailgun2Card
{
    public MagneticMovement() : base(1, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
        var mysteriousFlashlightType =
            AccessTools.TypeByName("TheHeroExpansion.TheHeroExpansionCode.Extensions.CustomMysteriousFlashlightExtension");
        if (mysteriousFlashlightType == null) return;
        CustomContentDictionary.AddModel(GetType());
        var addMethod = AccessTools.DeclaredMethod(mysteriousFlashlightType, "AddFlashlightCardForCustomCharacter");
        addMethod.Invoke(null, [this, ModelDb.Character<Character.TheRailgun2>()]);
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<MagneticMovementPower>(2)
    ];
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override CardPoolModel VisualCardPool => ModelDb.CardPool<TheRailgun2CardPool>();
    protected override HashSet<CardTag> CanonicalTags => [Enums.Ferrous];
    protected override async Task OnPlay(
        PlayerChoiceContext context,
        CardPlay play)
    {
        await PowerCmd.Apply<MagneticMovementPower>(context, Owner.Creature, DynamicVars["MagneticMovementPower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => this.DynamicVars["MagneticMovementPower"].UpgradeValueBy(1M);
}