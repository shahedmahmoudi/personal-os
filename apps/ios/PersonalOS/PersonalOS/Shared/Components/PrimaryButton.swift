import SwiftUI

struct PrimaryButton: View {

    let title: String
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            Text(title)
                .font(AppTypography.headline)
                .frame(maxWidth: .infinity)
                .padding(.vertical, AppSpacing.sm)
        }
        .buttonStyle(.borderedProminent)
        .tint(AppColors.primary)
    }
}

#Preview {
    PrimaryButton(title: "Create Task") {}
        .padding()
}