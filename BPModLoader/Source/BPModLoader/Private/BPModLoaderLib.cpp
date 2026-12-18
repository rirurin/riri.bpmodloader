// Copyright Epic Games, Inc. All Rights Reserved.

#include "BPModLoaderLib.h"

void UBPModLoaderLib::UsingModActor(AActor* ModActor)
{
	if (ModActor)
	{
		UE_LOG(LogCore, Display, TEXT("UsingModActor: %s"), *ModActor->GetPathName());
	}
}

void UBPModLoaderLib::LogVerbose(const FString Text)
{
	UE_LOG(LogCore, Display, TEXT("%s"), *Text);
}

void UBPModLoaderLib::LogDebug(const FString Text)
{
	UE_LOG(LogCore, Display, TEXT("%s"), *Text);
}

void UBPModLoaderLib::LogInformation(const FString Text)
{
	UE_LOG(LogCore, Display, TEXT("%s"), *Text);
}

void UBPModLoaderLib::LogWarning(const FString Text)
{
	UE_LOG(LogCore, Warning, TEXT("%s"), *Text);
}

void UBPModLoaderLib::LogError(const FString Text)
{
	UE_LOG(LogCore, Error, TEXT("%s"), *Text);
}