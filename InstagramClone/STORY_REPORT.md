# Instagram Clone — Stories Feature Technical Report

## 🚀 Implementation Summary
The Stories feature has been finalized with a focus on **security, data integrity, and premium user experience**. All business rules from the technical specification have been fully implemented and verified.

---

## 🛠 Backend Logic & Security
### 1. Auto-Delete & Lifecycle
- **Soft-Delete Enforcement:** All deletions (manual or via expiry) use the `IsDeleted` flag to preserve view/reaction history.
- **StoryMaintenanceService:** An `IHostedService` that:
  - Runs **hourly** to soft-delete stories older than 24 hours.
  - Runs **weekly** to hard-delete entries older than 7 days from the `IsDeleted` state.
- **UTC Consistency:** All timestamps use `DateTime.UtcNow` to avoid time-zone offsets.

### 2. Privacy & Filtering (CIA Triad - Confidentiality)
- **Private Profiles Check:** Stories of private accounts are now strictly inaccessible to non-followers, even via direct API calls.
- **Block Enforcement:** Story feeds automatically exclude blocked users in both directions.
- **Ownership Checks:** Every `Update` and `Delete` action validates the `UserId` of the requester.

### 3. Server-Side Validation & Integrity
- **Magic Bytes Validation:** Verifies actual file content (JPG/PNG) to prevent spoofed uploads.
- **Rate Limiting:** 
  - **Cooldown:** Implemented a 30-second cooldown between story posts.
  - **Daily Limit:** Maximum of 10 stories per user per 24 hours.
- **Strict Constraints:** DB-level check constraints for `Emoji` types and `StoryType`.

---

## 🎨 Frontend & UX Excellence
### 1. Dynamic Story Bar
- **Owner Priority:** Your avatar always appears first with a persistent `+` badge for easy multi-story uploads.
- **Ring Status:** Blue/Gradient rings for unseen stories; Grey for seen content.
- **Auto-Refresh:** The bar polls every 5 minutes to remove expired avatars without a refresh.

### 2. Advanced Story Viewer
- **Custom Timer:** Built with `requestAnimationFrame` for millisecond precision.
- **Pause on Hold:** Users can pause progression by holding their mouse/finger on the screen.
- **Contextual Duration:** 5s for images, 3s for text-only stories.
- **Interaction:** Smooth "Action Sheets" for options and real-time emoji reaction animations.

### 3. Navigation
- **Keyboard Support:** Arrow keys for next/prev; Escape to close.
- **Intelligent Starting:** Viewer automatically opens at the first **unseen** story in the collection.

---

## 📊 Database Schema Updates
- **New Tables:** `Stories`, `StoryViews`, `StoryReactions`.
- **Optimization:** Added composite indexes for faster feed generation and view tracking.
- **Constraints:** Enforced unique views/reactions per user per story.

---

## ⚡ Performance Optimization & Bug Fixes (Update 2026-04-24)
### 1. JS Architecture Cleanup
- **Syntax Resolution:** Fixed major JS errors in `stories.js` where event listeners (Keyboard, SignalR, Auto-refresh) were orphaned due to premature function closing.
- **Event Management:** Centralized all story viewer bindings within a robust `bindEvents` lifecycle.

### 2. High-Performance Feed Logic
- **Repository Evolution:** Added `IQueryable` exposure to the `GenericRepository` pattern, enabling advanced database projections without breaking abstraction.
- **Payload Optimization:** Rewrote `GetFeedStories` to use **SQL projections**. Instead of loading full story objects and massive view collections into memory, the system now fetches only the necessary scalar values.
- **Query Efficiency:** 
  - Eliminated **N+1 query issues** by using selective joining.
  - Offloaded `HasSeen` and `ViewCount` calculations to the database engine using subqueries.
  - Significantly reduced memory footprint and JSON payload size for the story bar.

---

**Build Status:** ✅ Stable & Optimized
**Commit Hash:** `f13c62e`
**Branch:** `feature/stories-implementation`

بناءً على الكود المكتوب في StoryService.cs، هو لا يختار كل الأكونتات العامة، بل يختار عدداً معيناً بناءً على شروط محددة جداً:

1. بيختار بناءً على إيه؟ (الشروط): الكود مش بيبحث في جدول "المستخدمين" أولاً، بل بيبحث في جدول "الستوريز" (القصص) نفسها، وبيختار الستوري التي ينطبق عليها الشروط التالية:

صاحبة الحساب غير خاص (!IsPrivate).
الستوري لسه شغالة ومنتهتش (ExpiresAt > now).
الستوري لم يتم حذفها بواسطة المستخدم (!IsDeleted).
2. الترتيب: بعد ما يجيب الستوريز اللي مطابقة للشروط دي، بيرتبهم من الأحدث إلى الأقدم بناءً على وقت النشر: OrderByDescending(s => s.CreatedAt)

3. العدد المعين: عشان الموقع ميبقاش بطيء ويحمل مئات القصص لزائر غير مسجل، الكود بيسحب أحدث 50 ستوري فقط: .Take(50)

الخلاصة: هو بيجيب أحدث 50 ستوري عامة على مستوى الموقع كله، وبعدين يجمّعهم بناءً على أصحابهم. يعني لو فيه 50 ستوري تخص 3 أشخاص فقط (مثلاً شخص نزل 20، وشخص 20، وشخص 10)، هيظهر للزائر الـ 3 أشخاص دول بس في الشريط.

لو حابب تغير الرقم ده وتخليه مثلاً يعرض أحدث 10 أشخاص فقط بدلاً من 50 ستوري، نقدر نعدل السطر .Take(50) بكل سهولة!