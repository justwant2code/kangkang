// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class kangkang : ModuleRules
{
	public kangkang(ReadOnlyTargetRules Target) : base(Target)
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
			"Slate",
			"HeadMountedDisplay",
			"WebSockets",
			"Json",
			"JsonUtilities",
			"Voice"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"kangkang",
			"kangkang/Variant_Platforming",
			"kangkang/Variant_Platforming/Animation",
			"kangkang/Variant_Combat",
			"kangkang/Variant_Combat/AI",
			"kangkang/Variant_Combat/Animation",
			"kangkang/Variant_Combat/Gameplay",
			"kangkang/Variant_Combat/Interfaces",
			"kangkang/Variant_Combat/UI",
			"kangkang/Variant_SideScrolling",
			"kangkang/Variant_SideScrolling/AI",
			"kangkang/Variant_SideScrolling/Gameplay",
			"kangkang/Variant_SideScrolling/Interfaces",
			"kangkang/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
