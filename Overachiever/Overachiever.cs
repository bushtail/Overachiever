using JetBrains.Annotations;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Servers;
using SPTarkov.Server.Core.Services;
using SPTarkov.Server.Core.Utils.Json;

namespace Overachiever;

[Injectable(TypePriority = OnLoadOrder.PostDBModLoader + 1), UsedImplicitly]
public class Overachiever(DatabaseServer databaseServer, LocaleService localeService, DatabaseService databaseService) : IOnLoad
{
    private static readonly MongoId _youAreNotMyBrother = new("6527ee4a647c29201011defe");

    private static readonly string[] _labyrinthLocaleIDs =
    [
        "693f872867f04be38f0c9334",
        "693f872867f04be38f0c9335",
        "693f872867f04be38f0c9336"
    ];

    private static readonly string[] _kindergartenLocaleIDs = 
    [
        "676211a171f6d2e2948c438b",
        "6762113d8eb168bb61eba23d",
        "67621192545a01759d763851"
    ];
    
    public Task OnLoad()
    {
        var achievements = databaseServer.GetTables().Templates.CustomAchievements;
        var customizations = databaseServer.GetTables().Hideout.Customisation;
        
        HandleKindergartenUnlock(achievements);
        HandleLabyrinthUnlock(customizations);

        var locales = localeService.GetLocaleDb();

        foreach (var (_, globalLocales) in databaseService.GetLocales().Global)
        {
            foreach (var id in _kindergartenLocaleIDs)
            {
                globalLocales.AddTransformer(transformer =>
                {
                    transformer![id] = "Earn the achievement You Are Not My Brother";
                    return transformer;
                });
            }

            foreach (var id in _labyrinthLocaleIDs)
            {
                globalLocales.AddTransformer(transformer =>
                {
                    transformer![id] = "Complete the task Indisputable Authority";
                    return transformer;
                });
            }
        }
        
        return Task.CompletedTask;
    }

    private static void HandleKindergartenUnlock(List<Achievement> achievements)
    {
        foreach (var achievement in achievements.Where(achievement => achievement.Id == _youAreNotMyBrother))
        {
            achievement.Rewards = 
            [
                new Reward
                {
                    Id = new MongoId("693f8c7e67f04be38f0c9338"),
                    Unknown = false,
                    IsHidden = false,
                    Target = "675844580ec1f5ab030c8ff6", // Kindergarten Floor (Synthetic grass)
                    Type = RewardType.CustomizationDirect
                },
                new Reward
                {
                    Id = new MongoId("693f8c7e67f04be38f0c9339"),
                    Unknown = false,
                    IsHidden = false,
                    Target = "6751af2d8e1a942952aefef2", // Kindergarten Walls (Tranquility)
                    Type = RewardType.CustomizationDirect
                },
                new Reward
                {
                    Id = new MongoId("693f8c7e67f04be38f0c933a"),
                    Unknown = false,
                    IsHidden = false,
                    Target = "6751af2d8e1a942952aefef2", // Kindergarten Ceiling (Sunshine)
                    Type = RewardType.CustomizationDirect
                }
            ];
        }
    }

    private static void HandleLabyrinthUnlock(HideoutCustomisation hideoutCustomisation)
    {
        var hcGlobals = hideoutCustomisation.Globals;
        if (hcGlobals == null) return;
        foreach (var global in hcGlobals)
        {
            global.Conditions = global.SystemName switch
            {
                "Wall_Labyrinth" =>
                [
                    new QuestCondition
                    {
                        Id = new MongoId("693f872867f04be38f0c9334"),
                        DynamicLocale = false,
                        ConditionType = "Quest",
                        Index = 0,
                        Target = new ListOrT<string>([], "693f872867f04be38f0c9336"),
                        Status = [QuestStatusEnum.Success]
                    }
                ],
                "Floor_Labyrinth" =>
                [
                    new QuestCondition
                    {
                        Id = new MongoId("693f872867f04be38f0c9335"),
                        DynamicLocale = false,
                        ConditionType = "Quest",
                        Index = 0,
                        Target = new ListOrT<string>([], "693f872867f04be38f0c9336"),
                        Status = [QuestStatusEnum.Success]
                    }
                ],
                "Ceiling_Labyrinth" =>
                [
                    new QuestCondition
                    {
                        Id = new MongoId("693f872867f04be38f0c9336"),
                        DynamicLocale = false,
                        ConditionType = "Quest",
                        Index = 0,
                        Target = new ListOrT<string>([], "693f872867f04be38f0c9336"),
                        Status = [QuestStatusEnum.Success]
                    }
                ],
                _ => global.Conditions
            };
        }
    }
}