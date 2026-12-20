import SwiftUI

struct AppCard<Content: View>: View {

    private let content: Content

    init(@ViewBuilder content: () -> Content) {
        self.content = content()
    }

    var body: some View {
        content
            .frame(
                maxWidth: .infinity,
                alignment: .leading
            )
            .padding(AppSpacing.md)
            .background(
                AppColors.surface,
                in: RoundedRectangle(
                    cornerRadius: AppRadius.lg
                )
            )
    }
}

#Preview {
    AppCard {
        VStack(alignment: .leading) {
            Text("Daily Planner")
                .font(AppTypography.headline)

            Text("Manage your daily tasks")
                .font(AppTypography.caption)
                .foregroundStyle(AppColors.textSecondary)
        }
    }
    .padding()
}