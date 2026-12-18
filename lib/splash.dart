import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/auth/data/auth_repo.dart';
import 'package:flutter_application_hungray/Features/auth/view/login_view.dart';
import 'package:flutter_application_hungray/root.dart';
import 'package:flutter_svg/svg.dart';
import 'package:gap/gap.dart';
import 'package:lottie/lottie.dart';

class SplashScreen extends StatefulWidget {
  const SplashScreen({super.key});

  @override
  State<SplashScreen> createState() => _SplashScreenState();
}

// أضفنا الـ SingleTickerProviderStateMixin لتوفير الـ vsync للأنيميشن
class _SplashScreenState extends State<SplashScreen>
    with SingleTickerProviderStateMixin {
  late AnimationController _controller;
  late Animation<double> _animation;

  AuthRepo authRepo = AuthRepo();

  Future<void> checkLogin() async {
    try {
      final user = await authRepo.autoLogin();

      if (!mounted) return;

      if (authRepo.isGuest) {
        Navigator.pushReplacement(
          context,
          MaterialPageRoute(builder: (context) => Root()),
        );
      } else if (user != null) {
        Navigator.pushReplacement(
          context,
          MaterialPageRoute(builder: (context) => Root()),
        );
      } else {
        Navigator.pushReplacement(
          context,
          MaterialPageRoute(builder: (context) => LoginView()),
        );
      }
    } catch (e) {
      debugPrint('Erorr From slpash :${e.toString()}');
      // Never stay on the splash screen: fall back to the login screen.
      if (!mounted) return;
      Navigator.pushReplacement(
        context,
        MaterialPageRoute(builder: (context) => const LoginView()),
      );
    }
  }

  @override
  void initState() {
    super.initState();

    _controller = AnimationController(
      duration: const Duration(milliseconds: 1500),
      vsync: this,
    );

    // 2. تطبيق منحنى حركة مرن (بونص خفيف ولطيف عند الظهور)
    _animation = CurvedAnimation(
      parent: _controller,
      curve: Curves.easeOutBack,
    );

    // 3. تشغيل الأنيميشن
    _controller.forward();

    // 4. الانتقال للشاشة التالية بعد 3 ثوانٍ
    Future.delayed(const Duration(seconds: 6), () {
      if (!mounted) return;
      checkLogin();
    });
  }

  @override
  void dispose() {
    // مهم جداً للتخلص من المتحكم في الذاكرة لتجنب أي Memory Leak
    _controller.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: AppColors.primary,
      body: Center(
        child: Column(
          children: [
            const Spacer(),
            // هنا قمنا بلف اللوغو بالأنيميشن الخاص بالـ Scale والـ Fade
            FadeTransition(
              opacity: _controller,
              child: ScaleTransition(
                scale: _animation,
                child: SvgPicture.asset(
                  "assets/logo/logo.svg",
                  width: MediaQuery.sizeOf(context).width.clamp(0, 440) * 0.50,
                ),
              ),
            ),
            const Gap(16),
            Flexible(
              child: Lottie.asset(
                "assets/animation/Hamburger Loading.json",
                repeat: true,
                height: 120,
                animate: !MediaQuery.disableAnimationsOf(context),
              ),
            ),
            const Spacer(),
          ],
        ),
      ),
    );
  }
}
