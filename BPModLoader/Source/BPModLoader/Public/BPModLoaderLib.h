// Copyright Epic Games, Inc. All Rights Reserved.

#pragma once

#include "CoreMinimal.h"
#include "Kismet/BlueprintFunctionLibrary.h"
#include "BPModLoaderLib.generated.h"

UCLASS()
class BPMODLOADER_API UBPModLoaderLib : public UBlueprintFunctionLibrary
{
	GENERATED_BODY()

	/*
	* Pass a ModActor reference to your C# code
	*/
	UFUNCTION(BlueprintCallable, Category = "BPModLoader")
	static void UsingModActor(AActor* ModActor);

	/*
	* Write a verbose message to the Reloaded-II console
	*/
	UFUNCTION(BlueprintCallable, Category = "BPModLoader")
	static void LogVerbose(const FString Text);
	
	/*
	* Write a debug message to the Reloaded-II console
	*/
	UFUNCTION(BlueprintCallable, Category = "BPModLoader")
	static void LogDebug(const FString Text);

	/*
	* Write an informative message to the Reloaded-II console
	*/
	UFUNCTION(BlueprintCallable, Category = "BPModLoader")
	static void LogInformation(const FString Text);
	
	/*
	* Write a warning to the Reloaded-II console
	*/
	UFUNCTION(BlueprintCallable, Category = "BPModLoader")
	static void LogWarning(const FString Text);

	/*
	* Write an error to the Reloaded-II console
	*/
	UFUNCTION(BlueprintCallable, Category = "BPModLoader")
	static void LogError(const FString Text);
};
