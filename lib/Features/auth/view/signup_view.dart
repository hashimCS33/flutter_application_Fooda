import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/auth_cubit.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/auth_states.dart';
import 'package:flutter_application_hungray/Features/auth/view/login_view.dart';
import 'package:flutter_application_hungray/Features/auth/widgets/custom_btn.dart';
import 'package:flutter_application_hungray/Features/auth/widgets/custom_user_text_filed.dart';
import 'package:flutter_application_hungray/shared/custom_snack.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_svg/svg.dart';
import 'package:gap/gap.dart';

class SignupView extends StatelessWidget {
  const SignupView({super.key});

  @override
  Widget build(BuildContext context) {
    return BlocProvider(create: (_) => AuthCubit(), child: const _SignupBody());
  }
}

class _SignupBody extends StatelessWidget {
  const _SignupBody();

  void _submit(BuildContext context) {
    final cubit = context.read<AuthCubit>();
    if (cubit.formKey.currentState!.validate()) {
      cubit.signup(
        cubit.nameController.text.trim(),
        cubit.emailController.text.trim(),
        cubit.passwordController.text.trim(),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    return BlocListener<AuthCubit, AuthStates>(
      listener: (context, state) {
        if (state is AuthSignupSuccess) {
          Navigator.pushAndRemoveUntil(
            context,
            MaterialPageRoute(builder: (c) => const LoginView()),
            (route) => false,
          );
        }
        if (state is AuthError) {
          ScaffoldMessenger.of(
            context,
          ).showSnackBar(CustomSnackBar(state.message));
        }
      },
      child: Scaffold(
        body: SafeArea(
          child: Form(
            key: context.read<AuthCubit>().formKey,
            child: SingleChildScrollView(
              physics: const BouncingScrollPhysics(
                parent: AlwaysScrollableScrollPhysics(),
              ),
              keyboardDismissBehavior: ScrollViewKeyboardDismissBehavior.onDrag,
              child: Padding(
                padding: EdgeInsets.symmetric(
                  horizontal: ((MediaQuery.sizeOf(context).width - 440) / 2)
                      .clamp(20.0, double.infinity),
                ),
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
                      "Create an account",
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
                      controller: context.read<AuthCubit>().nameController,
                      labelText: "Name",
                    ),
                    const Gap(10),
                    CustomUserTextField(
                      controller: context.read<AuthCubit>().emailController,
                      labelText: "Email",
                      keyboardType: TextInputType.emailAddress,
                    ),
                    const Gap(10),
                    CustomUserTextField(
                      controller: context.read<AuthCubit>().passwordController,
                      labelText: "Password",
                      isPassword: true,
                      suffixIcon: Icon(
                        Icons.lock,
                        color: Colors.white54,
                        size: 18,
                      ),
                    ),
                    const Gap(24),
                    BlocBuilder<AuthCubit, AuthStates>(
                      builder: (context, state) {
                        final isLoading = state is AuthLoading;
                        return isLoading
                            ? const CupertinoActivityIndicator(
                              color: AppColors.primary,
                            )
                            : CustomAuthBtn(
                              onTap: () => _submit(context),
                              text: "Sign up",
                              textColor: Colors.white,
                              color: AppColors.primary,
                              fontsize: 16,
                              fontweight: FontWeight.w600,

                              width: double.infinity,
                              backgroundColor: AppColors.primary,
                            );
                      },
                    ),
                    const Gap(12),
                    CustomAuthBtn(
                      onTap: () {
                        Navigator.pushAndRemoveUntil(
                          context,
                          MaterialPageRoute(builder: (c) => const LoginView()),
                          (route) => false,
                        );
                      },
                      text: 'Back to login',
                      color: AppColors.primary,
                      width: double.infinity,
                      backgroundColor: AppColors.surface,
                    ),
                    const Gap(32),
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
