angular.module('Invoicing').directive('user', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/UserModel.html',
        controller: function ($scope, $http) {

            $scope.toggle = true;
            // Load Role
            $scope.loadRole = function () {
                $http.get('/User/GetRole').then(function (response) {
                    $scope.role = response.data;

                }, function (error) {
                    console.error('Error loading Role:', error);

                });
            };

            // Open Modal
            $scope.openUserModal = function (user = null) {
                $scope.isEditing = !!user;
                $scope.currentUser = user ? angular.copy(user) : {};
                $scope.loadRole();
                $scope.passwordVisible = false;
                $('#userModal').modal('show');
            };

            // Save Customer
            $scope.saveUser = function () {
                //if (isProcessing) return;
                //isProcessing = true;
                const url = $scope.isEditing ? '/User/UpdateUser/' + $scope.currentUser.id : '/User/CreateUsers';
                $http.post(url, $scope.currentUser).then(function (response) {
                    if (response.data.success) {
                        Swal.fire({
                            title: 'Success',
                            text: response.data.message || 'Operation successful!',
                            icon: 'success',
                            confirmButtonText: 'OK'
                        });
                        $scope.onSuccess();
                        $('#userModal').modal('hide');
                    } else {
                        Swal.fire({
                            title: 'Error!',
                            text: response.data.message || 'There was an issue adding the User.',
                            icon: 'error',
                            confirmButtonText: 'Try Again'
                        });
                    }
                //    isProcessing = false;
                }, function (error) {
                    Swal.fire({
                        title: 'Error',
                        text: 'An error occurred.',
                        icon: 'error',
                        confirmButtonText: 'OK'
                    });
                //    isProcessing = false;
                });
            };

            // Toggle Password
            // Toggle password visibility
            $scope.togglePassword = function () {
                $scope.passwordVisible = !$scope.passwordVisible;
            };
            //$scope.togglePassword = function () {
            //    $scope.toggle = !$scope.toggle

            //    $scope.inputtype = $scope.toggle ? 'password' : 'text';
            //    $scope.icons = $scope.toggle ? 'fa-eye-slash' : 'fa-eye';
            //}
            //$scope.loadPlants = function () {
            //    $http.get('/Master/GetPlants').then(function (response) {
            //        $scope.plants = response.data;
            //    }, function (error) {
            //        console.error('Error loading plants:', error);
            //    });
            //};

        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openUserModal(data);
                };
            }
        }
};
});