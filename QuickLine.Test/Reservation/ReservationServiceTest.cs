using QuickLine.Application.Interfaces;
using QuickLine.Infrastructure.Test_Repo;

namespace QuickLine.Test.Reservation;

public class ReservationServiceTest
{
    private IReservationRepository _mockRepository;
    private List<Domain.Models.Reservation> _fullReservationList;
    private List<Domain.Models.Reservation> _correctReservationList;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new InMemoryReservationRepository();
        _fullReservationList = CreateFullListOfReservations();
        _correctReservationList = CreateCorrectListOfReservations();
    }

    [Test]
    public async Task UploadReservationToDB_DateValid()
    {
        //Create new reservation
        //Reservation has correct date 
        //Returns true when reservation date and todays date match
        
        //Arrange
        Domain.Models.Reservation reservation = new();
        DateTime correctDate = new DateTime();
        
        //Act
        reservation.reservationDate = DateTime.UtcNow.Date;
        var result = await _mockRepository.PostReservationAsync(reservation);
        
        //Assert
        Assert.That(result, Is.EqualTo(reservation.reservationDate.Date == DateTime.Today));
    }

    [Test]
    public async Task UploadReservationToDB_DateNotValid()
    {
        //Create new reservation
        //Reservation has wrong date 
        //Returns true when reservation date and todays date doesn't match
        
        //Arrange
        Domain.Models.Reservation reservation = new();
        DateTime wrongDate = new DateTime();
        
        //Act
        reservation.reservationDate = wrongDate.AddDays(1);
        var result = await _mockRepository.PostReservationAsync(reservation);
        
        //Assert
        Assert.That(result, Is.Not.EqualTo(reservation.reservationDate.Date == DateTime.Today));
    }
    
    [Test]
    public async Task UploadReservationToDB_ReturnTrueOnSuccess()
    {
        //Upload reservation to database
        //Set reservation date to UTC now 
        //Return true on success
        
        //Arrange
        Domain.Models.Reservation reservation = new();
        
        //Act
        reservation.reservationDate = DateTime.UtcNow.Date;
        
        var result = await _mockRepository.PostReservationAsync(reservation);
        
        //Assert
        Assert.That(result, Is.True);
    }
    
    [Test]
    public async Task GetReservationFromDB_ReturnTrueOnReservationsOfCorrectDate()
    {
        //Feed reservations to mock repository
        //Load reservations from mock repository
        //Filter reservations based on date - happens in inMemoryReservationRepository
        
        //Arrange
        List<Domain.Models.Reservation> reservationsListFromDB = new();
        
        
        //Act
        foreach (var reservation in _fullReservationList)
        {
            await _mockRepository.PostReservationAsync(reservation);
        }
        
        reservationsListFromDB = await _mockRepository.GetReservationsAsync();
        
        
        //Assert
        Assert.That(reservationsListFromDB, Is.EquivalentTo(_correctReservationList));
    }
    
    
    //Helper method that feeds a list with both "correct" and "incorrect" reservations
    public List<Domain.Models.Reservation> CreateFullListOfReservations()
    {
        Domain.Models.Reservation correctReservation1 = new();
        Domain.Models.Reservation correctReservation2 = new();
        Domain.Models.Reservation correctReservation3 = new();
        Domain.Models.Reservation wrongReservation1 = new();
        Domain.Models.Reservation wrongReservation2 = new();
        
        correctReservation1.reservationDate = DateTime.UtcNow.Date;
        correctReservation2.reservationDate = DateTime.UtcNow.Date;
        correctReservation3.reservationDate = DateTime.UtcNow.Date;
        wrongReservation1.reservationDate = new DateTime(2023, 10, 17);
        wrongReservation2.reservationDate = new DateTime(2023, 12, 1);

        List<Domain.Models.Reservation> fullList = new();
        
        fullList.Add(correctReservation1);
        fullList.Add(correctReservation2);
        fullList.Add(correctReservation3);
        fullList.Add(wrongReservation1);
        fullList.Add(wrongReservation2);
        
        return fullList;
    }

    
    //Helper method to filter out "incorrect" reservations and return a list of "correct" reservations
    public List<Domain.Models.Reservation> CreateCorrectListOfReservations()
    {
        List<Domain.Models.Reservation> correctList = new();
        foreach (var reservation in _fullReservationList)
        {
            if (reservation.reservationDate == DateTime.UtcNow.Date)
            {
                correctList.Add(reservation);
            }
        }

        return correctList;
    }
    
}