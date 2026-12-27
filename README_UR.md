# C9 Ludo — Unity Android Project Foundation

یہ ایک اصل C9 Ludo پروجیکٹ کی بنیاد ہے، مکمل تیار شدہ آن لائن گیم نہیں۔

## شامل چیزیں
- Unity 2022.3 LTS project structure
- بنیادی Ludo turn / dice / token movement rules
- 2 یا 4 کھلاڑیوں کے لیے game session model
- lobby اور room کے لیے data models
- Firebase کے لیے واضح service interfaces / integration نقاط
- Android APK بنانے کے لیے GitHub Actions workflow
- setup اور اگلے implementation مراحل

## ضروری حقیقت
اس ZIP میں Yalla Ludo کا کوڈ، گرافکس یا proprietary assets شامل نہیں۔ اس میں ابھی حقیقی Firebase credentials، Firebase SDK، production multiplayer server، voice-chat provider، gifts/payment backend، مکمل 3D board art یا تیار شدہ scenes شامل نہیں ہیں۔ لہٰذا اسے upload کرنے سے مکمل Yalla Ludo جیسی live game خودبخود نہیں بنے گی۔

## استعمال
1. Unity Hub میں Unity 2022.3 LTS (Android Build Support, SDK/NDK, OpenJDK سمیت) انسٹال کریں۔
2. اس فولڈر کو Unity Hub میں Add کریں۔
3. Unity میں Android platform منتخب کریں۔
4. اپنے Firebase project کے لیے Firebase Unity SDK اور `google-services.json` الگ سے شامل کریں۔
5. GitHub Actions کے لیے repository secret `UNITY_LICENSE` configure کریں۔
6. پہلے local prototype بنائیں، پھر Firebase Auth/Realtime Database یا Firestore اور Cloud Functions integrate اور test کریں۔

## اہم
GitHub Actions کی workflow Unity license secret کے بغیر کامیابی سے Unity build نہیں کر سکتی۔ Firebase اور voice services کے لیے اپنے provider credentials درکار ہیں۔
