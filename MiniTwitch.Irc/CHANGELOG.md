# MiniTwitch.Irc changelog

## 4.0.0
This release marks the removal of .NET 8 and .NET 9 as target frameworks, as both versions are out-of-support by now. .NET 11 is now targeted.
### Minor changes
- Added support for GIF message tags (`Privmsg.Gifs` and `MessageGif`)
- Added `ISubNotice.IsFreeTrial` for free trial subscription notices
***

## 3.1.0
### Minor changes
- Added modiversary usernotice support (#222)
- Added `Privmsg.IsLeadMod` (#201)
- Added `MessageAuthor.IsBot` (#212)
- Added message interception support to `IrcClient` (#198)
- Added viewer milestone usernotice events (#196)
***

## 3.0.0
- Target frameworks updated to include .NET 10
### Minor changes
- Added ChannelGoal to relevant usernotice events (#175)
- Added IIrcClient interface (#175)
- Improvments to parsing logic (#175)
- Handle GLOBALUSERSTATE events (#178)
***

## 2.0.2
### Minor changes
- Added source-only tag (#160)
***

## 2.0.1
### Minor changes
- Updated logging in `IrcMembershipClient`
***

## 2.0.0
This release marks the removal of .NET 6 and .NET 7 as target frameworks, as both versions are out-of-support by now.
***

## 1.3.0

### Breaking changes
- Hype Chat has been removed

### Minor changes
- Added a boolean for point-redeemed highlighted messages `Privmsg.IsHighlighted` (#135)
- Added shared chat tags `Privmsg.Source` (#128)

***

## 1.2.16

### Minor changes
- `IrcClient` now has the property `IsConnected` for checking whether the underlying WebSocket is connected
- Added support for gigantified emote and animated message tags
- Added `Msg_warned` to `NoticeType` enum

***

## 1.2.13

### Minor changes

- Added support for `msg-param-community-gift-id` tag for gift usernotice

***

## 1.2.11

### Minor changes

- Added `CustomRewardId` property to privmsg struct

***

## 1.2.10

### Minor changes

- Updated logging strings for joining suspended/renamed/disabled/deleted channels

### Dev

- Changed internal tag values to match `ReadOnlySpan<byte>.MSum()` rather than `.Sum()`. Usages of the latter were also switched
- Tag values of Hype Chat have been removed