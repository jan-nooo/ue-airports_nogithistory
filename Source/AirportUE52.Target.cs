// Fill out your copyright notice in the Description page of Project Settings.

using UnrealBuildTool;
using System.Collections.Generic;

public class AirportUE52Target : TargetRules
{
	public AirportUE52Target(TargetInfo Target) : base(Target)
	{
		// bOverrideBuildEnvironment = true;
		Type = TargetType.Game;
		//DefaultBuildSettings = BuildSettingsVersion.V2;
        DefaultBuildSettings = BuildSettingsVersion.V5;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_6;
		
        //BuildConfiguration.bAllowLTCG = true;

        ExtraModuleNames.AddRange( new string[] { "AirportUE52" } );
	}
}
