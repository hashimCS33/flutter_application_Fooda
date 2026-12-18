# CLAUDE.md

Context for Claude Code. Read this first; update it after every change or decision.

## Project
Flutter food ordering app (package `flutter_application_hungray`). State: `flutter_bloc` (one Cubit per screen). Network: Dio through `ApiService`.

```
lib/
  main.dart, splash.dart, root.dart   app theme, splash, bottom navigation
  Core/        constants, network, utils
  shared/      widgets used by many screens
  Features/<name>/{view(s), widgets, cubit, data}
```

Commands: `flutter analyze`, `flutter run -d emulator-5554`. The app's API base URL points at the host machine, so the backend must be running.

## Rules (from the owner)
- UI and performance only, editing existing files. No restructuring.
- No new files or folders without approval.
- Do not change the API, login logic or order logic.
- One screen stage at a time: update this file, then wait for approval.
- Do not commit unless asked.

## Design rules
All in `lib/Core/Constanst/app_Colors.dart`:
- `AppColors`: `primary` (dark green), `surface`, `chip`, `textPrimary`, `textMuted`, `placeholder`, `star`.
- `AppSpacing`: `sm` 8, `md` 12, `lg` 16, `page` 20, `navClearance` 96 (room for the floating navigation bar).
- `AppRadius`: `card` 16, `image` 12, `pill` 30.
- `AppShadows.soft`: the only card/field shadow.
- Text sizes: title 24, chip 16, card name 15, body 12.
- Every list screen needs loading (skeleton), empty and error (with Retry) states.

## Decisions
- 2026-12-18: `ProductRepo.getproducts` no longer swallows errors, so Home can tell "server failed" from "no results". Request, endpoint and parsing unchanged. Only caller: `HomeCubit`.

## Session state
- Stage 1 (Home) and `CLAUDE.md`: approved by owner.
- Stage 2 (Product Details) and the three Home fixes: code written, `flutter analyze` has no errors, **not tested** (work was interrupted for the splash issue).
- Navigation bar: restyled (owner asked), **waiting for owner approval**.
- Splash freeze: investigated, see below.
- Next stages (not started): cart, checkout, order history, profile, login, sign up.

## Splash freeze (2026-12-18)
- Evidence: the Dart code keeps running (3 s heartbeat) but the frame counter stops after 25-34 frames, so later screens are never drawn. The login check took 15 ms, and the backend answers the emulator. It does not happen on every start.
- Likely cause (not proven): the emulator's graphics, not app code. Try Cold Boot, then Graphics = Software, or a real device.

## Noticed, not changed (needs approval)
- `root.dart` does not keep pages alive, so Home may reload on return.
- `CartRepo.addToCart` ignores the error object from `ApiService.post`, so "Added to cart Successfully" can show after a failure (order logic).
- The splash waits a fixed 6 s (its comment says 3).
- `test/widget_test.dart` is the default counter test and does not match the app.

## Change log
### 2026-12-18 - Navigation bar
- `root.dart`: white floating bar, dark green pill on the selected tab, labels always visible, filled selected icons, Profile no longer shows a back arrow when selected. Tab switching unchanged.
- Seen: a row on another screen overflows at 320 px width with large text (not the bar; screen not yet identified).

### 2026-12-18 - Splash
- `splash.dart`: if the login check throws, go to the login screen instead of staying on the splash. This is a safety net, not the cause of the freeze.

### 2026-12-18 - Stage 2: Product Details and Home fixes (not tested)
- Home: "Hungray" -> "Hungry"; category buttons filter the loaded list by matching the word in name/description (products have no category field); heart toggles a favorite kept in memory until the app closes.
- Product Details: unified style, image placeholder, loading/empty/error states with Retry, lazy horizontal lists, narrower rebuilds, "Add to Cart" disabled while sending.
- `product_repo.dart`: `getToppings` and `getOptions` now pass errors on, like `getproducts`. Requests unchanged.

### 2026-12-18 - Stage 1: Home screen
- Added this file.
- `app_Colors.dart`: design values.
- `card_item.dart`: white card, image loading placeholder, smaller image decode size, flexible image height.
- `food_catrgory.dart`, `search_field.dart`: unified style.
- `user_header.dart`: no overflow on long names, fewer profile reads.
- `HomeView.dart`: adaptive grid, narrower rebuilds, skeleton/empty/error states, pull to refresh, space above the navigation bar.
- `home_states.dart`, `home_cubit.dart`: error flag, retry, refresh.
- `product_repo.dart`: see Decisions.

### 2026-12-18 - Full visual pass
- The owner approved keeping the floating navigation and completing all screens in one pass for this task. This supersedes the pending stage notes above.
- Extended the existing green theme with a warm canvas, mint selections, amber accents, outlined forms and cards. Refined splash, Home, product options, cart, checkout, order history, profile and authentication screens in place.
- Cart and history show skeletons and retry states. Checkout retains the existing payment selection, calculations and callbacks. No Cubit, repository, model, API, dependency or route changes in this pass.
- Android debug build installed on emulator-5554. Checked navigation, guest profile, login, signup, cart and history loading and error states, plus Home and cart at 320 dp. Restored the emulator display size. Live products and orders did not load, so populated flows and checkout still need runtime verification.
- Flutter analysis reported 4 existing warnings and 18 infos with no errors. The existing counter test still fails at widget_test.dart line 19.
- Existing risk left unchanged under the visual-only scope. Checkout can receive the string "null" before cart data arrives and calls double.parse on that value.

### 2026-12-18 - Cart fetch error
- User requested a fix for the ApiErorr cast on GET /cart. Preserve the HTTP status on empty error responses and check for ApiErorr before parsing cart JSON. Cart shows a local message and keeps checkout disabled until cart data exists.
- Unauthenticated /api/cart returned 401 with an empty body. Verified guest cart sign-in guidance and live Home products on emulator-5554. Authenticated cart was not tested. Analysis has no errors and the existing counter test still fails.

### 2026-12-18 - Hide technical errors
- Order history now checks the API result before parsing. Removed its cross-tab snackbar and retained inline Retry. Auth, profile and cart actions use app-written failure text instead of exceptions.
- Verified guest Home to Profile and History to Profile on Android. No exception popup appeared. Flutter analysis reported no errors.
