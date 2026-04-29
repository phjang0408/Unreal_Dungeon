// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class Unreal_Dungeon : ModuleRules
{
	public Unreal_Dungeon(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"Unreal_Dungeon",
			"Unreal_Dungeon/Variant_Platforming",
			"Unreal_Dungeon/Variant_Platforming/Animation",
			"Unreal_Dungeon/Variant_Combat",
			"Unreal_Dungeon/Variant_Combat/AI",
			"Unreal_Dungeon/Variant_Combat/Animation",
			"Unreal_Dungeon/Variant_Combat/Gameplay",
			"Unreal_Dungeon/Variant_Combat/Interfaces",
			"Unreal_Dungeon/Variant_Combat/UI",
			"Unreal_Dungeon/Variant_SideScrolling",
			"Unreal_Dungeon/Variant_SideScrolling/AI",
			"Unreal_Dungeon/Variant_SideScrolling/Gameplay",
			"Unreal_Dungeon/Variant_SideScrolling/Interfaces",
			"Unreal_Dungeon/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
