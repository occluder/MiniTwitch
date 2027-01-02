# MiniTwitch.Helix Changelog

## 3.0.0
This release marks the removal of .NET 8 and .NET 9 as target frameworks, as both versions are out-of-support by now. .NET 11 is now targeted.

### Minor Changes
- Added `CreateCustomPowerUp`, `UpdateCustomPowerUp`, and `DeleteCustomPowerUp` endpoints
- Added the `onlyManageableRewards` parameter to `GetCustomPowerUp`
- Added `IsFreeTrial` to `BroadcasterSubscriptions` and `UserSubscription` responses

### Fixes
- `GetAdSchedule` and `SnoozeNextAd` now deserialize the documented Unix timestamps (seconds) to `DateTime?`
- `GetEventSubSubscriptions` now treats `condition` as a JSON object, and exposes `is_batching_enabled` and conduit transports
- Added the missing event subscription and conduit shard statuses
- Unknown EventSub status values now deserialize to `EventSubStatus.Unknown` instead of `Enabled`
- `GetChannelStreamSchedule` now exposes the top-level `pagination` object, and its results can be paginated
- `CreateChannelStreamScheduleSegment` and `UpdateChannelStreamScheduleSegment` now send `duration` as an integer in minutes
- `UpdateChannelGuestStarSettings` now uses `PATCH`, and Guest Star responses match the documented `audio`/`video` fields
- `GetGuestStarInvites` now sends the session ID as `session_id` instead of using the ID as the parameter name
- `GetUserBlockList` now supports filtering by one or more `user_id`s
- `GetChannelGuestStarSettings` now reads `group_layout` and a nullable `browser_source_token`
- Added `views.live_config` and `views.config` to extension responses, and `broadcaster_id` to extension configuration segments
- Added the missing locale values for content classification labels
- `GetCustomRewardRedemption` no longer requires `status` when `id` is specified
- `GetBroadcasterSubscriptions` now exposes `points` and `total` as nullable when they are omitted, and handles the empty `gifter_id` sent for non-gift subscriptions
- Query parameters that are Boolean now serialize as lowercase `true`/`false`

### Breaking Changes
- EventSub `Condition` is now `IReadOnlyDictionary<string, string>`
- `CreatedSubscription.Info.Status` is now `EventSubStatus` instead of `string`
- `SnoozedAd` timestamps are now nullable
- `BroadcasterSubscriptions.Points` and `Total` are now nullable, and `GifterId` is nullable
- `ChannelExtensions.Views` members are now nullable, because only the views an extension supports are returned
- Guest Star session guests no longer expose `user_name`/`user_login` and use `Audio`/`Video`
- `NewScheduleSegment`/`UpdatedScheduleSegment` replace `DurationHours` with `Duration` (minutes)
- `UpdateGuestStarSlot` requires `destinationSlotId`
- `UpdateGuestStarSlotSettings` no longer accepts `volume`, and now requires at least one of `isAudioEnabled`, `isVideoEnabled`, or `isLive`
- `DeleteGuestStarSlot` takes `shouldReinviteGuest` as a Boolean
- `LabelLocale.pt_BT` was renamed to `pt_BR`
- `ExtensionPubSubMessage.BroadcasterId` is nullable, and a global-broadcast constructor was added
***

## 2.1.0
### Minor Changes
- Added `Get Custom Power-up` endpoint (#223)
- Added `for_source_only` parameter to `SendChatAnnouncement` (#221)
- Added `conduit_id` parameter to `GetEventSubSubscriptions` (#220)
- Added pinned message endpoints (#217)
- Added `Add Suspicious Status` and `Remove Suspicious Status` endpoints (#205)
- Updated `CreateClip` and added `CreateClipFromVOD` (#203)
***

## 2.0.0
- Target frameworks updated to include .NET 10
***

## 1.0.4
### Fixes
- Fixed DateTime parameters not being formatted to RFC3339 (again)

## 1.0.3
### Minor Changes
- Marked `GetHypeTrainEvents` as deprecated (#181)
- Added `Get Hype Train Status` Endpoint (#173)
- Added `Get Clips Download` Endpoint (#182)
- Added `Get Authorization By User` Endpoint (#186)

### Fixes
- Parameters for the `Get Clips` endpoint are now mutually exclusive, conforming to docs (#189)
- Fixed DateTime parameters not being formatted to RFC3339 (#191)
***

## 1.0.2
### Minor Changes
- Added ForSourceOnly property to ChatMessage (#161)
- Added subscription_id to GetEventSubSubscriptions response (#164)

### Fixes
- Fixed CustomReward related issues (#157)
- Fixed enum converter parsing and add more detailed exceptions (#158)
***

## 1.0.1
### Minor changes
- Updated relevant eventsub models to include conduit fields/properties.
- Added missing content classification label ids.
- Set `DefaultVersionPolicy` for API calls to `HttpVersionPolicy.RequestVersionOrHigher`.

### Fixes
- Fixed several deserialization issues and missing properties on `ChannelsInformation.Information`.
***

## 1.0.0
- No longer in pre-release!
- Added some missing content classification ids (#136)

This release marks the removal of .NET 6 and .NET 7 as target frameworks, as both versions are out-of-support by now.
***

## 0.4.2-prerelease

### Minor Changes
- Added IAsyncEnumerable pagination API `HelixResult<T>.EnumeratePages()` (#122)
- Added links to the API reference page for every call (#120)

### Fixes
- Fixed getting 0 as the ChannelId for followed channels (#123)
- Fixed deserialization exception in `GetBannedUsers()` (#121)

## 0.4.1-prerelease

### Fixes
-  Fix getting JsonException when a result without value is a success (#119)

****

## 0.4.0-prerelease

### Breaking changes
- `SortedHelixWrapper` has been removed (#110)

### Minor Changes
- Changing the token of `HelixWrapper` is now possible through `HelixWrapper.Client.ChangeToken()` (#110)
- Added `Warn Chat User` endpoint (#111)
- Error messages are now provided from Helix responses rather than scraped data (#115)

### Fixes
- Fixed an exception that occurs when empty strings are provided to SnakeCase.ConvertToCase
- Fixed an exception that occurs when calling `GetChatSettings()` on a channel that does not have any special modes enabled 
- The HttpResponseMessage from making calls with HttpClient now gets disposed (#118)

****

## 0.3.0-prerelease

### Minor changes
- Added `Get User Emotes` endpoint (#83)
- Added Conduit endpoints (#87)
- Added `Get Unban Requests` endpoint (#91)
- Added `Resolve Unban Requests` endpoint (#93)

### Fixes
- Fixed NullReferenceException when attempting to validate certain token types

### Development changes
- Updated naming policy used for (de)serialization

****

## 0.2.3-prerelease

### Minor changes

- Added "Send Chat Message" endpoint

****

## 0.2.2-prerelease

### Minor changes

- Added "Get Moderated Channels" endpoint
- Added a semaphore lock to token validation to ensure consistency

### Fixes

- [Updated "Get Ad Schedule" response](https://dev.twitch.tv/docs/change-log/#:~:text=2023%E2%80%9112%E2%80%9111)