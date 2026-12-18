import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/auth_cubit.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/auth_states.dart';
import 'package:flutter_application_hungray/Features/auth/view/signup_view.dart';
import 'package:flutter_application_hungray/Features/auth/widgets/custom_btn.dart';
import 'package:flutter_application_hungray/Features/auth/widgets/custom_user_text_filed.dart';
import 'package:flutter_application_hungray/root.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_svg/svg.dart';
import 'package:gap/gap.dart';
import 'package:lottie/lottie.dart';

class LoginView extends StatelessWidget {
  const LoginView({super.key});

  @override
  Widget build(BuildContext context) {
    return BlocProvider(create: (_) => AuthCubit(), child: const _LoginBody());
  }
}

class _LoginBody extends StatelessWidget {
  const _LoginBody();

  @override
  Widget build(BuildContext context) {
    final cubit = context.read<AuthCubit>();

    return BlocListener<AuthCubit, AuthStates>(
      listener: (context, state) {
        if (state is AuthSuccess) {
          Navigator.pushAndRemoveUntil(
            context,
            MaterialPageRoute(builder: (_) => const Root()),
            (route) => false,
          );
        }

        if (state is AuthError) {
          ScaffoldMessenger.of(
            context,
          ).showSnackBar(SnackBar(content: Text(state.message)));
        }
      },
      child: Scaffold(
        body: SafeArea(
          child: SingleChildScrollView(
            padding: EdgeInsets.symmetric(
              horizontal: ((MediaQuery.sizeOf(context).width - 440) / 2).clamp(
                20.0,
                double.infinity,
              ),
            ),
            child: Form(
              key: cubit.formKey,
              child: Column(
                children: [
                  Gap(
                    (MediaQuery.sizeOf(context).height * 0.12).clamp(
                      32.0,
                      120.0,
                    ),
                  ),
                  SvgPicture.asset(
                    "assets/logo/logo.svg",
                    colorFilter: const ColorFilter.mode(
                      AppColors.primary,
                      BlendMode.srcIn,
                    ),
                    height: 40,
                  ),
                  const Gap(28),
                  const Text(
                    "Welcome back",
                    textAlign: TextAlign.center,
                    style: TextStyle(
                      color: AppColors.textPrimary,
                      fontSize: 24,
                      fontWeight: FontWeight.w700,
                      letterSpacing: -0.6,
                    ),
                  ),
                  const Gap(20),
                  CustomUserTextField(
                    controller: cubit.emailController,
                    labelText: "Email Address",
                    keyboardType: TextInputType.emailAddress,
                  ),
                  const Gap(10),
                  CustomUserTextField(
                    controller: cubit.passwordController,
                    labelText: "Password",
                    isPassword: true,
                    keyboardType: TextInputType.visiblePassword,
                  ),
                  const Gap(24),

                  BlocBuilder<AuthCubit, AuthStates>(
                    builder: (context, state) {
                      final isLoading = state is AuthLoading;
                      return CustomAuthBtn(
                        onTap: () {
                          if (cubit.formKey.currentState!.validate()) {
                            cubit.login(
                              cubit.emailController.text.trim(),
                              cubit.passwordController.text.trim(),
                            );
                          }
                        },
                        text: 'Log in',
                        color: Colors.white,
                        backgroundColor: AppColors.primary,
                        width: double.infinity,
                        height: 54,
                        isLoading: isLoading,
                      );
                    },
                  ),

                  const Gap(16),

                  Row(
                    children: [
                      Expanded(
                        child: SizedBox(
                          child: CustomAuthBtn(
                            onTap: () {
                              Navigator.push(
                                context,
                                MaterialPageRoute(
                                  builder: (_) => const SignupView(),
                                ),
                              );
                            },
                            text: 'Sign up',
                            color: AppColors.primary,
                            fontsize: 16,
                            backgroundColor: AppColors.surface,
                          ),
                        ),
                      ),
                      const Gap(10),
                      Expanded(
                        child: SizedBox(
                          child: CustomAuthBtn(
                            onTap: () {
                              Navigator.pushAndRemoveUntil(
                                context,
                                MaterialPageRoute(builder: (_) => const Root()),
                                (route) => false,
                              );
                            },
                            text: 'Guest',
                            showbroder: false,
                            color: AppColors.primary,
                            fontsize: 16,
                            backgroundColor: AppColors.chip,
                          ),
                        ),
                      ),
                    ],
                  ),
                  const Gap(12),

                  Lottie.asset(
                    'assets/animation/hamburger.json',
                    height: 184,
                    animate: !MediaQuery.disableAnimationsOf(context),
                    width: double.infinity,
                    fit: BoxFit.contain,
                  ),
                ],
              ),
            ),
          ),
        ),
      ),
    );
  }
}
