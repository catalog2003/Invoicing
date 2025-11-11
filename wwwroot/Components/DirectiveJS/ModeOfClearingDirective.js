angular.module('Invoicing').directive('modeofclearing', function () {
    return {
        restrict: 'E',
        scope: {
            onSuccess: '&'
        },
        templateUrl: '/Components/Html/ModeOfClearingModel.html',
        controller: function ($scope, $http) {

            // Open Modal
            $scope.openModeOfClearingModal = function (model = null) {
                $scope.isEditing = !!model;
                $scope.currentModeOfClearing = model ? angular.copy(model) : {};
                $('#ModeOfClearingDetailsModal').modal('show');
            };

            // Save
            $scope.ModeOfClearingSave = function () {
                const url = $scope.isEditing
                    ? '/Master/UpdateModeOfClearing/' + $scope.currentModeOfClearing.id
                    : '/Master/CreateModeOfClearing';

                $http.post(url, $scope.currentModeOfClearing).then(function (response) {
                    if (response.data.success) {
                        toastr.success('Mode Of Clearing Added');
                        $scope.onSuccess();
                        $('#ModeOfClearingDetailsModal').modal('hide');
                    } else {
                        toastr.error(response.data.message || 'Failed to add Mode Of Clearing');
                    }
                }, function () {
                    toastr.error('Error while adding');
                });
            };
        },
        link: function (scope, element, attrs, ctrl) {
            if (attrs.trigger) {
                scope.$parent[attrs.trigger] = function (data) {
                    scope.openModeOfClearingModal(data);
                };
            }
        }
    };
});
