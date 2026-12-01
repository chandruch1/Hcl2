import { Component, importProvidersFrom, inject, output } from '@angular/core';
import { Hotel } from '../../../services/shared/hotel';
import { AddHotelDto } from '../list-hotels/list-hotels';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-add-hotel',
  styleUrl: './add-hotel.css',
  templateUrl: './add-hotel.html',
})
export class AddHotel {
  private HotelService = inject(Hotel);
  hotel= output<void>();

  NewHotel : AddHotelDto = {
    hotelName : '',
    hotelMail: '',
    hotelPhoneNo: '',
    availableRooms: 0,
    totalRooms: 0,
    hotelAddress: '',
    ownerName: ''
  }

  AddHotel(form : any) : void{
    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }
    this.HotelService.AddHotel(this.NewHotel).subscribe({
      next : (Response)=>{
        alert(`Hotel Added Sucessfully`);
        this.hotel.emit();

        form.Reset();

        this.NewHotel={
          hotelName : '',
          hotelMail: '',
          hotelPhoneNo: '',
          availableRooms: 0,
          totalRooms: 0,
          hotelAddress: '',
          ownerName: ''
        }
      },
      error:(err)=>{
        alert(`Hotel Added Failed`)
      }
    });
  }
}
