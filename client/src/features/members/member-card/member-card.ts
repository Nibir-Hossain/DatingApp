import { Component, computed, inject, input } from '@angular/core';
import { Member } from '../../../types/member';
import { RouterLink } from '@angular/router';
import { AgePipe } from '../../../core/pipes/age-pipe';
import { LikesService } from '../../../core/services/likes-service';

@Component({
  selector: 'app-member-card',
  imports: [RouterLink, AgePipe],
  templateUrl: './member-card.html',
  styleUrl: './member-card.css',
})
export class MemberCard {
  private likesService = inject(LikesService);
  member = input.required<Member>();
  hasLiked = computed(() => {
    return this.likesService.likeIds().includes(this.member().id);
  });

  toggleLike(event: Event) {
    event.stopPropagation();
    let targetMemberId = this.member().id;
    this.likesService.toggleLike(targetMemberId).subscribe({
      next: () => {
        if (this.hasLiked()) {
          this.likesService.likeIds.update((ids) => ids.filter((x) => x != targetMemberId));
        } else {
          this.likesService.likeIds.update((ids) => [...ids, targetMemberId]);
        }
      },
    });
  }
}
