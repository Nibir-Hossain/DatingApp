import { Component, inject, OnInit, signal } from '@angular/core';
import { AdminService } from '../../../core/services/admin-service';
import { PhotosForApproval } from '../../../types/member';

@Component({
  selector: 'app-photo-management',
  imports: [],
  templateUrl: './photo-management.html',
  styleUrl: './photo-management.css',
})
export class PhotoManagement implements OnInit {
  private adminService = inject(AdminService);

  protected photosForApproval = signal<PhotosForApproval[]>([]);

  ngOnInit(): void {
    this.adminService.getPhotosForApproval().subscribe({
      next: (photos) => {
        this.photosForApproval.set(photos);
      },
    });
  }

  approvePhoto(photoId: number) {
    this.adminService.approvePhoto(photoId).subscribe({
      next: () => {
        this.updateCurrenPhotos(photoId);
      },
    });
  }

  rejectPhoto(photoId: number) {
    this.adminService.rejectPhoto(photoId).subscribe({
      next: () => {
        this.updateCurrenPhotos(photoId);
      },
    });
  }

  private updateCurrenPhotos(photoId: number) {
    this.photosForApproval.update((currentPhotos) =>
      currentPhotos.filter((photo) => photo.photoId !== photoId),
    );
  }
}
