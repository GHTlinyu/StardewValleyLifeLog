
using HarmonyLib;
using StardewModdingAPI;
using StardewValleyLifeLog.Data;
using StardewValleyLifeLog.Events.Listeners;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.UI;

namespace StardewValleyLifeLog;

public class ModEntry : Mod
{
    private static readonly TimeSpan EventQueueShutdownTimeout = TimeSpan.FromSeconds(5);

    public override void Entry(IModHelper helper)
    {
        UiRuntime.Initialize(helper, Monitor);
        var harmony = new Harmony(ModManifest.UniqueID);
        harmony.PatchAll(typeof(ModEntry).Assembly);

        var gameEventService = new GameEventService(this.Monitor);

        helper.Events.GameLoop.GameLaunched += (_, _) =>
        {
            if (Database.Initialize(helper.DirectoryPath, Monitor))
            {
                gameEventService.Start();
            }
        };

        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
            gameEventService.Shutdown(EventQueueShutdownTimeout);

        var npcDialogueEventListener = new NpcDialogueEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        npcDialogueEventListener.Register();

        var hoeDiggingEventListener = new HoeDiggingEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        hoeDiggingEventListener.Register();

        var itemPurchasedEventListener = new ItemPurchasedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        itemPurchasedEventListener.Register();

        var itemSoldEventListener = new ItemSoldEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        itemSoldEventListener.Register();

        var trashCanSearchEventListener = new TrashCanSearchEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        trashCanSearchEventListener.Register();

        var cropPlantingEventListener = new CropPlantingEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        cropPlantingEventListener.Register();

        var cropWateringEventListener = new CropWateringEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        cropWateringEventListener.Register();

        var cropFertilizingEventListener = new CropFertilizingEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        cropFertilizingEventListener.Register();

        var treePlantingEventListener = new TreePlantingEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        treePlantingEventListener.Register();

        var grassPlantingEventListener = new GrassPlantingEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        grassPlantingEventListener.Register();

        var cropHarvestEventListener = new CropHarvestEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        cropHarvestEventListener.Register();

        var fishCaughtEventListener = new FishCaughtEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        fishCaughtEventListener.Register();

        var forageCollectedEventListener = new ForageCollectedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        forageCollectedEventListener.Register();

        var treeChoppedEventListener = new TreeChoppedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        treeChoppedEventListener.Register();

        var oreMinedEventListener = new OreMinedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        oreMinedEventListener.Register();

        var museumDonationEventListener = new MuseumDonationEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        museumDonationEventListener.Register();

        var questEventListener = new QuestEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        questEventListener.Register();

        var itemCraftedEventListener = new ItemCraftedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        itemCraftedEventListener.Register();

        var itemCookedEventListener = new ItemCookedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        itemCookedEventListener.Register();

        var monsterDefeatedEventListener = new MonsterDefeatedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        monsterDefeatedEventListener.Register();

        var playerFaintedEventListener = new PlayerFaintedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        playerFaintedEventListener.Register();

        var milestoneEventListener = new MilestoneEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        milestoneEventListener.Register();

        var artisanGoodsHarvestEventListener = new ArtisanGoodsHarvestEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        artisanGoodsHarvestEventListener.Register();

        var animalPettedEventListener = new AnimalPettedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        animalPettedEventListener.Register();

        var animalProduceCollectedEventListener = new AnimalProduceCollectedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        animalProduceCollectedEventListener.Register();

        var skillLevelUpEventListener = new SkillLevelUpEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        skillLevelUpEventListener.Register();

        var bombExplodedEventListener = new BombExplodedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        bombExplodedEventListener.Register();

        var npcGiftEventListener = new NpcGiftEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        npcGiftEventListener.Register();

        var npcFriendshipChangedEventListener = new NpcFriendshipChangedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        npcFriendshipChangedEventListener.Register();

        var npcHeartEventEventListener = new NpcHeartEventEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        npcHeartEventEventListener.Register();

        var playerOutfitChangedEventListener = new PlayerOutfitChangedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        playerOutfitChangedEventListener.Register();

        var tvWatchedEventListener = new TvWatchedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        tvWatchedEventListener.Register();

        var homeDecorationEventListener = new HomeDecorationEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        homeDecorationEventListener.Register();

        var phoneCallEventListener = new PhoneCallEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        phoneCallEventListener.Register();

        var calendarViewedEventListener = new CalendarViewedEventListener(
            helper,
            this.Monitor,
            gameEventService
        );
        calendarViewedEventListener.Register();

        Monitor.Log(
            "我的第一个 SMAPI MOD 加载成功！",
            LogLevel.Info
        );
    }
}
