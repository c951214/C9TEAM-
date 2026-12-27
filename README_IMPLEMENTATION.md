# Implementation map

- Game/: deterministic local rules foundation. Add board-path indices, safe squares,
  capture logic, exact-finish rules, six bonus turns, disconnect handling and unit tests.
- Rooms/: room DTO and service contract. Implement with authenticated Firebase transactions
  or a trusted backend; never trust client-supplied coin balances or winners.
- Services/: contracts only. Add Firebase Auth, database listeners, moderation and voice SDK.
- UI/: placeholder bootstrap only. Build production lobby, room screens, board, profiles and settings.
- Economy/: create server-authoritative wallet, ledger, gifts and rewards before showing purchasable items.

Recommended server-authoritative flow:
client action -> authenticated Cloud Function / game server -> validate turn and dice ->
persist canonical state -> broadcast update to room members.
