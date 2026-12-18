import 'dart:io';

import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/profile_cubit.dart';
import 'package:flutter_application_hungray/Features/auth/cubit/profile_states.dart';
import 'package:flutter_application_hungray/Features/auth/data/user_model.dart';
import 'package:flutter_bloc/flutter_bloc.dart';
import 'package:flutter_application_hungray/Features/auth/view/login_view.dart';
import 'package:flutter_application_hungray/Features/auth/widgets/custom_btn.dart';
import 'package:flutter_application_hungray/shared/custom_snack.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:flutter_svg/svg.dart';
import 'package:skeletonizer/skeletonizer.dart';
import '../widgets/custom_user_text_filed.dart';
import 'package:flutter_application_hungray/Core/Constanst/app_Colors.dart';
import 'package:gap/gap.dart';

class ProfileView extends StatefulWidget {
  const ProfileView({super.key});

  @override
  State<ProfileView> createState() => _ProfileViewState();
}

class _ProfileViewState extends State<ProfileView> {
  final TextEditingController _name = TextEditingController();
  final TextEditingController _email = TextEditingController();
  final TextEditingController _address = TextEditingController();
  final TextEditingController _password = TextEditingController();
  final TextEditingController _visa = TextEditingController();

  bool _editingVisa = false;

  void _fill(UserModel? user) {
    if (user == null) return;
    _name.text = user.name ?? '';
    _email.text = user.Email ?? '';
    _address.text = user.address ?? "55 Najfa, IRAQ";
    _visa.text = user.visa ?? '';
  }

  void pickImage() => context.read<ProfileCubit>().pickImage();

  void removeImage() => context.read<ProfileCubit>().removeImage(
    name: _name.text.trim(),
    email: _email.text.trim(),
    address: _address.text.trim(),
    visa: _visa.text.trim(),
  );

  void updateProfileData() => context.read<ProfileCubit>().updateProfile(
    name: _name.text.trim(),
    email: _email.text.trim(),
    address: _address.text.trim(),
    visa: _visa.text.trim(),
  );

  void logout() => context.read<ProfileCubit>().logout();

  @override
  void dispose() {
    _name.dispose();
    _email.dispose();
    _address.dispose();
    _password.dispose();
    _visa.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return BlocListener<ProfileCubit, ProfileState>(
      listenWhen:
          (p, c) =>
              p.user != c.user ||
              c.message != null ||
              c.status == ProfileStatus.loggedOut,
      listener: (context, state) {
        if (state.status == ProfileStatus.loggedOut) {
          Navigator.pushAndRemoveUntil(
            context,
            MaterialPageRoute(builder: (_) => const LoginView()),
            (_) => false,
          );
          return;
        }
        if (state.message != null) {
          ScaffoldMessenger.of(context).showSnackBar(
            CustomSnackBar(state.message!, bottom: AppSpacing.navClearance),
          );
        }
        _fill(state.user);
      },
      child: _buildContent(context),
    );
  }

  Widget _buildContent(BuildContext context) {
    final state = context.watch<ProfileCubit>().state;
    final isGuest = state.isGuest;
    final userModel = state.user;
    final SelectedImage = state.selectedImage;
    final isLoading = state.status == ProfileStatus.updating;
    if (!isGuest) {
      return RefreshIndicator(
        displacement: 60,
        color: Colors.white,
        backgroundColor: AppColors.primary,
        onRefresh: () async {
          await context.read<ProfileCubit>().refresh();
        },
        child: GestureDetector(
          onTap: () {
            FocusScope.of(context).unfocus();
          },
          child: Scaffold(
            appBar: AppBar(
              automaticallyImplyLeading: false,
              title: const Text('Profile'),
              leading: IconButton(
                tooltip: 'Back',
                onPressed: () => Navigator.pop(context),
                icon: const Icon(CupertinoIcons.back),
              ),
              actions: [
                IconButton(
                  tooltip: 'Settings',
                  onPressed: () {},
                  icon: SvgPicture.asset(
                    'assets/icons/settings.svg',
                    height: 22,
                    colorFilter: const ColorFilter.mode(
                      AppColors.primary,
                      BlendMode.srcIn,
                    ),
                  ),
                ),
              ],
            ),
            body: SingleChildScrollView(
              physics: const AlwaysScrollableScrollPhysics(),
              padding: EdgeInsets.symmetric(
                horizontal: ((MediaQuery.sizeOf(context).width - 520) / 2)
                    .clamp(20.0, double.infinity),
              ).copyWith(
                bottom:
                    AppSpacing.navClearance +
                    MediaQuery.paddingOf(context).bottom,
              ),
              child: Skeletonizer(
                enabled: userModel == null,
                child: Column(
                  children: [
                    const Gap(16),
                    Center(
                      child: Container(
                        height: 100,
                        width: 100,
                        decoration: BoxDecoration(
                          shape: BoxShape.circle,
                          border: Border.all(color: AppColors.line, width: 1.5),
                        ),
                        child: Padding(
                          padding: const EdgeInsets.all(
                            4,
                          ), // الفراغ الابيض بين البوردر والصورة
                          child: ClipOval(
                            child: Container(
                              color: AppColors.chip,
                              child:
                                  SelectedImage != null
                                      ? Image.file(
                                        File(SelectedImage),
                                        fit: BoxFit.cover,
                                        width: double.infinity,
                                        height: double.infinity,
                                      )
                                      : (userModel?.imageUrl != null &&
                                          userModel!.imageUrl!.isNotEmpty)
                                      ? Image.network(
                                        userModel.imageUrl!,
                                        fit: BoxFit.cover,
                                        width: double.infinity,
                                        height: double.infinity,
                                        errorBuilder:
                                            (context, error, builder) => Icon(
                                              Icons.person,
                                              size: 60,
                                              color: AppColors.primary,
                                            ),
                                      )
                                      : Icon(
                                        Icons.person,
                                        size: 60,
                                        color: AppColors.primary,
                                      ),
                            ),
                          ),
                        ),
                      ),
                    ),
                    const Gap(8),
                    Wrap(
                      alignment: WrapAlignment.center,
                      spacing: 12,
                      children: [
                        TextButton.icon(
                          onPressed: pickImage,
                          icon: const Icon(Icons.camera_alt_outlined, size: 18),
                          label: const Text('Upload photo'),
                        ),
                        TextButton.icon(
                          onPressed: removeImage,
                          style: TextButton.styleFrom(
                            foregroundColor: AppColors.danger,
                          ),
                          icon: const Icon(Icons.delete_outline, size: 18),
                          label: const Text('Remove photo'),
                        ),
                      ],
                    ),
                    const Gap(30),

                    // User information fields
                    SizedBox(
                      width: double.infinity,
                      child: Column(
                        children: [
                          CustomUserTextField(
                            controller: _name,
                            labelText: 'Name',
                            keyboardType: TextInputType.name,
                            hinttext: 'Enter your Name',
                          ),

                          Gap(10),
                          CustomUserTextField(
                            controller: _email,
                            labelText: 'Email',
                            keyboardType: TextInputType.emailAddress,
                            hinttext: 'Enter your Email',
                          ),

                          Gap(10),
                          CustomUserTextField(
                            controller: _address,
                            labelText: 'Delivery address',
                            keyboardType: TextInputType.streetAddress,
                            hinttext: 'Enter your Delivery address',
                          ),
                        ],
                      ),
                    ),

                    Gap(20),
                    const Align(
                      alignment: AlignmentDirectional.centerStart,
                      child: Text(
                        'Payment method',
                        style: TextStyle(
                          fontSize: 16,
                          fontWeight: FontWeight.w700,
                        ),
                      ),
                    ),
                    const Gap(12),
                    _editingVisa
                        ? Row(
                          crossAxisAlignment: CrossAxisAlignment.center,
                          children: [
                            Expanded(
                              child: CustomUserTextField(
                                controller: _visa,
                                labelText: 'Visa card',
                                keyboardType: TextInputType.number,
                                hinttext: 'Card number',
                              ),
                            ),
                            IconButton(
                              onPressed:
                                  () => setState(() => _editingVisa = false),
                              icon: Icon(
                                CupertinoIcons.check_mark_circled_solid,
                                color: AppColors.primary,
                              ),
                            ),
                          ],
                        )
                        : Material(
                          color: Colors.transparent,
                          borderRadius: BorderRadius.circular(15),
                          child: InkWell(
                            borderRadius: BorderRadius.circular(15),
                            onTap: () => setState(() => _editingVisa = true),
                            child: Container(
                              padding: const EdgeInsets.symmetric(
                                vertical: 14,
                                horizontal: 16,
                              ),
                              decoration: BoxDecoration(
                                color: AppColors.primary,
                                borderRadius: BorderRadius.circular(15),
                              ),
                              child: Row(
                                children: [
                                  CustomText(
                                    text: 'VISA',
                                    fontweight: FontWeight.w800,
                                    fontsize: 18,
                                    color: Colors.white,
                                  ),
                                  Gap(16),
                                  Expanded(
                                    child: Column(
                                      crossAxisAlignment:
                                          CrossAxisAlignment.start,
                                      children: [
                                        CustomText(
                                          text: 'Debit card',
                                          fontweight: FontWeight.w600,
                                          fontsize: 15,
                                          color: Colors.white,
                                        ),
                                        Gap(4),
                                        CustomText(
                                          text:
                                              (userModel?.visa != null &&
                                                      userModel!
                                                          .visa!
                                                          .isNotEmpty)
                                                  ? '•••• •••• •••• ${userModel.visa!.length >= 4 ? userModel.visa!.substring(userModel.visa!.length - 4) : userModel.visa}'
                                                  : 'Add card',
                                          fontweight: FontWeight.w400,
                                          fontsize: 13,
                                          color: Colors.white70,
                                        ),
                                      ],
                                    ),
                                  ),
                                  const Icon(
                                    Icons.edit_outlined,
                                    color: Colors.white,
                                    size: 20,
                                  ),
                                ],
                              ),
                            ),
                          ),
                        ),
                    const Gap(24),
                    SizedBox(
                      width: double.infinity,
                      child: ElevatedButton(
                        onPressed: isLoading ? null : updateProfileData,
                        child:
                            isLoading
                                ? const CupertinoActivityIndicator(
                                  color: AppColors.primary,
                                )
                                : const Text('Save changes'),
                      ),
                    ),
                    const Gap(8),
                    TextButton.icon(
                      onPressed: logout,
                      icon: const Icon(Icons.logout_rounded),
                      label: const Text('Log out'),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ),
      );
    } else if (isGuest) {
      return Scaffold(
        body: Center(
          child: SingleChildScrollView(
            padding: const EdgeInsets.fromLTRB(20, 40, 20, 96),
            child: Column(
              children: [
                const CircleAvatar(
                  radius: 36,
                  backgroundColor: AppColors.chip,
                  child: Icon(
                    Icons.person_outline_rounded,
                    color: AppColors.primary,
                    size: 36,
                  ),
                ),
                const Gap(16),
                const Text(
                  'Guest profile',
                  style: TextStyle(fontSize: 24, fontWeight: FontWeight.bold),
                ),
                const Gap(20),
                CustomAuthBtn(
                  onTap: () {
                    Navigator.pushReplacement(
                      context,
                      MaterialPageRoute(builder: (c) => LoginView()),
                    );
                  },
                  text: 'Log in',
                  width: 200,
                  color: Colors.white,
                  backgroundColor: AppColors.primary,
                ),
              ],
            ),
          ),
        ),
      );
    }
    return SizedBox();
  }
}
