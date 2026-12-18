import 'package:flutter/cupertino.dart';
import 'package:flutter/material.dart';
import 'package:flutter_application_hungray/shared/custom_text.dart';
import 'package:gap/gap.dart';

SnackBar CustomSnackBar(errorMsg, {double bottom = 30}) {
  return SnackBar(
    padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 14),
    margin: EdgeInsets.only(bottom: bottom, left: 20, right: 20),
    elevation: 0,
    behavior: SnackBarBehavior.floating,
    clipBehavior: Clip.antiAliasWithSaveLayer,

    content: Row(
      children: [
        Icon(CupertinoIcons.info, color: Colors.white),
        Gap(14),

        Expanded(
          child: CustomText(
            text: errorMsg,
            color: Colors.white,
            fontsize: 14,
            fontweight: FontWeight.w600,
          ),
        ),
      ],
    ),
  );
}
