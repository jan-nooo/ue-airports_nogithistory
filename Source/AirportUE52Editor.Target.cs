// Fill out your copyright notice in the Description page of Project Settings.

using UnrealBuildTool;
using System.Collections.Generic;

public class AirportUE52EditorTarget : TargetRules
{
	public AirportUE52EditorTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		// DefaultBuildSettings = BuildSettingsVersion.V2;
		DefaultBuildSettings = BuildSettingsVersion.V5;
		// IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_6;
		// CppStandard = CppStandardVersion.Cpp20;
		// BuildEnvironment = TargetBuildEnvironment.Unique;
		// bOverrideBuildEnvironment = true;

		ExtraModuleNames.AddRange( new string[] { "AirportUE52" } );
	}
}
